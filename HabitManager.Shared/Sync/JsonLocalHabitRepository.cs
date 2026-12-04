using System.Text.Json;
using HabitManager.Models;

namespace HabitManager.Shared.Sync;

public sealed class JsonLocalHabitRepository : ILocalHabitRepository  // saģenerēja MI
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);  // lai vienlaikus tikai viens varētu strādāt ar failu
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public JsonLocalHabitRepository(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path must not be empty.");

        _filePath = filePath;
    }

    public async Task<List<CachedHabitItem>> GetCachedHabitsAsync()
    {
        await _lock.WaitAsync();
        try
        {
            var state = await LoadStateUnsafeAsync();
            return state.Habits.ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<CachedHabitItem?> GetByLocalOrServerIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        await _lock.WaitAsync();
        try
        {
            var state = await LoadStateUnsafeAsync();
            return FindHabitItem(state, id);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task UpsertCachedHabitAsync(CachedHabitItem item)
    {
        if (item is null)
            throw new ArgumentException("CachedHabitItem in UpsertCachedHabitAsync cannot be null.");

        if (item.LocalHabitId == Guid.Empty)
            item.LocalHabitId = Guid.NewGuid();  // garantējam, ka visiem atjaunotiem/pievienotiem ieradumiem ir lokāls ID

        await _lock.WaitAsync();
        try
        {
            var state = await LoadStateUnsafeAsync();

            var existingIndex = state.Habits.FindIndex(x => x.LocalHabitId == item.LocalHabitId || (item.Habit.Id != Guid.Empty && x.Habit.Id == item.Habit.Id));

            if (existingIndex >= 0)  // ja atjaunojam ieradumu
            {
                if (state.Habits[existingIndex].LocalHabitId != Guid.Empty && item.Habit.Id != Guid.Empty)
                    item.LocalHabitId = state.Habits[existingIndex].LocalHabitId;  // nezaudējam lokālu ID

                state.Habits[existingIndex] = item;
            }
            else  // ja pievienojam ieradumu
            {
                state.Habits.Add(item);
            }

            await SaveStateUnsafeAsync(state);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task RemoveByLocalOrServerIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return;

        await _lock.WaitAsync();
        try
        {
            var state = await LoadStateUnsafeAsync();

            var existing = state.Habits.FirstOrDefault(x => x.LocalHabitId == id || (x.Habit.Id != Guid.Empty && x.Habit.Id == id));

            if (existing is null)
                return;

            state.Habits.Remove(existing);
            state.PendingServerIdLocalIds.Remove(existing.LocalHabitId);
            state.ResolvedServerIds.Remove(existing.LocalHabitId);

            await SaveStateUnsafeAsync(state);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task AttachCompletionRecordAsync(Guid habitId, CompletionRecordDto record)
    {
        if (record is null)
            throw new ArgumentException("CompletionRecordDto in AttachCompletionRecordAsync cannot be null.");

        await _lock.WaitAsync();
        try
        {
            var state = await LoadStateUnsafeAsync();
            var cached = FindHabitItem(state, habitId);
            if (cached is null)
                return;

            if (cached.Habit.History is null)
                cached.Habit.History = new List<CompletionRecordDto>();

            bool alreadyExists = cached.Habit.History.Any(x => (record.Id != Guid.Empty && x.Id == record.Id) || (record.Id == Guid.Empty && x.CompletedAt.Date == record.CompletedAt.Date));  // nelaižam divus ierakstus ar vienu ID / tajā pašā datumā

            if (alreadyExists)
                return;

            cached.Habit.History.Add(record);

            await SaveStateUnsafeAsync(state);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task MarkHabitPendingServerIdAsync(Guid localHabitId)
    {
        if (localHabitId == Guid.Empty)
            return;

        await _lock.WaitAsync();
        try
        {
            var state = await LoadStateUnsafeAsync();

            if (!state.ResolvedServerIds.ContainsKey(localHabitId))
                state.PendingServerIdLocalIds.Add(localHabitId);

            await SaveStateUnsafeAsync(state);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<Guid?> TryResolveServerHabitIdAsync(Guid localHabitId)
    {
        if (localHabitId == Guid.Empty)
            return null;

        await _lock.WaitAsync();
        try
        {
            var state = await LoadStateUnsafeAsync();

            if (state.ResolvedServerIds.TryGetValue(localHabitId, out var resolvedId) && resolvedId != Guid.Empty)  // ja jau atradām šim ieradumam reālu ID
                return resolvedId;

            var cached = state.Habits.FirstOrDefault(x => x.LocalHabitId == localHabitId);  // ja iepriekš neatradām
            if (cached is not null && cached.Habit.Id != Guid.Empty)
            {
                state.ResolvedServerIds[localHabitId] = cached.Habit.Id;
                state.PendingServerIdLocalIds.Remove(localHabitId);
                await SaveStateUnsafeAsync(state);
                return cached.Habit.Id;
            }

            return null;  // ja nevaram atrast
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<List<SyncQueueItem>> GetPendingOperationsAsync()
    {
        await _lock.WaitAsync();
        try
        {
            var state = await LoadStateUnsafeAsync();
            return state.Operations
                .Select(x => x.Item)
                .OrderBy(x => x.CreatedAt)
                .ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task EnqueueAsync(SyncQueueItem item)
    {
        if (item is null)
            throw new ArgumentException("SyncQueueItem in EnqueueAsync cannot be null.");

        if (item.OperationId == Guid.Empty)
            item.OperationId = Guid.NewGuid();

        await _lock.WaitAsync();
        try
        {
            var state = await LoadStateUnsafeAsync();

            var existingIndex = state.Operations.FindIndex(x => x.Item.OperationId == item.OperationId);
            if (existingIndex >= 0)
                state.Operations[existingIndex].Item = item;  // ja jau ir operācija ar šādu ID, pārrakstām
            else
                state.Operations.Add(item);  // ja nav, pievienojam

            await SaveStateUnsafeAsync(state);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task RemoveOperationAsync(Guid operationId)
    {
        if (operationId == Guid.Empty)
            return;

        await _lock.WaitAsync();
        try
        {
            var state = await LoadStateUnsafeAsync();
            var entry = state.Operations.FirstOrDefault(x => x.Item.OperationId == operationId);
            if (entry is null)
                return;

            state.Operations.Remove(entry);
            await SaveStateUnsafeAsync(state);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task ApplyRemoteHabitsAsync(IEnumerable<HabitDto> remoteHabits)
    {
        if (remoteHabits is null)
            throw new ArgumentException("IEnumerable<HabitDto> in ApplyRemoteHabitsAsync cannot be null.");

        var remoteList = remoteHabits.Where(h => h.Id != Guid.Empty).ToList();  // filtrēšana
        var remoteById = remoteList.ToDictionary(h => h.Id);  // kārtošana

        await _lock.WaitAsync();
        try
        {
            var state = await LoadStateUnsafeAsync();

            // Paņemam CreateHabit operācijas, vispirms vecus:
            var createOpsByLocalId = state.Operations
                .Where(o => o.OperationType == SyncOperationType.CreateHabit &&
                            o.LocalHabitId.HasValue &&
                            o.LocalHabitId.Value != Guid.Empty)
                .GroupBy(o => o.LocalHabitId!.Value)
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.CreatedAt).First());

            // Savācam aizņemtus ID, lai ignorētu tos:
            var claimedRemoteIds = new HashSet<Guid>(remoteById.Keys.Where(id =>
                state.Habits.Any(c => c.Habit is not null && c.Habit.Id == id) ||
                state.ResolvedServerIds.Values.Contains(id)));

            // Servera ID piesaistīšana ieradumam:
            foreach (var pendingLocalId in state.PendingServerIdLocalIds.ToList())
            {
                var localCached = state.Habits.FirstOrDefault(c => c.LocalHabitId == pendingLocalId);  // atlasām ieradumu
                if (localCached is null)
                {
                    state.PendingServerIdLocalIds.Remove(pendingLocalId);
                    continue;
                }

                if (state.ResolvedServerIds.TryGetValue(pendingLocalId, out var alreadyResolved) && alreadyResolved != Guid.Empty)
                {
                    state.PendingServerIdLocalIds.Remove(pendingLocalId);
                    continue;
                }

                if (!createOpsByLocalId.TryGetValue(pendingLocalId, out var createOp) || string.IsNullOrWhiteSpace(createOp.PayloadJson))
                    continue;

                var createDto = JsonSerializer.Deserialize<CreateHabitDto>(createOp.PayloadJson, _jsonOptions);
                if (string.IsNullOrWhiteSpace(createDto?.Title))
                    continue;

                var matchedRemote = remoteList.FirstOrDefault(r => !claimedRemoteIds.Contains(r.Id) && string.Equals(r.Title, createDto.Title, StringComparison.OrdinalIgnoreCase));  // meklējam sākotnējo ieraduma nosaukumu serverī

                if (matchedRemote is not null)
                {
                    state.ResolvedServerIds[pendingLocalId] = matchedRemote.Id;  // lai nākamās operācijas rindā zinātu reālu ID
                    state.PendingServerIdLocalIds.Remove(pendingLocalId);
                    claimedRemoteIds.Add(matchedRemote.Id);
                    localCached.Habit = matchedRemote;  // atjaunojam ieradumu ar servera datiem
                }
            }

            // Veidojam jaunu ieradumu sarakstu kešam:
            var updatedCache = new List<CachedHabitItem>();
            var seenRemoteIds = new HashSet<Guid>();

            foreach (var cached in state.Habits)
            {
                Guid? effectiveServerId = cached.Habit is not null && cached.Habit.Id != Guid.Empty
                    ? cached.Habit.Id
                    : state.ResolvedServerIds.TryGetValue(cached.LocalHabitId, out var mapped) && mapped != Guid.Empty
                        ? mapped
                        : null;

                if (effectiveServerId.HasValue)  // ja reāls ID jau zināms
                {
                    if (remoteById.TryGetValue(effectiveServerId.Value, out var remoteHabit))
                    {
                        cached.Habit = remoteHabit;
                        updatedCache.Add(cached);  // saglabājam ar aktuāliem datiem no servera
                        seenRemoteIds.Add(remoteHabit.Id);
                    }
                }
                else if (createOpsByLocalId.ContainsKey(cached.LocalHabitId) ||
                         state.PendingServerIdLocalIds.Contains(cached.LocalHabitId))  // ja ieradums gaida izveidošanu
                {
                    updatedCache.Add(cached);  // saglabājam kā ir
                }
            }

            // Jaunu ieradumu no servera pievienošana kešam:
            foreach (var remoteHabit in remoteList)
            {
                if (!seenRemoteIds.Contains(remoteHabit.Id))
                {
                    updatedCache.Add(new CachedHabitItem
                    {
                        LocalHabitId = Guid.NewGuid(),  // ģenerējam lokālu ID
                        Habit = remoteHabit
                    });
                }
            }

            state.Habits = updatedCache;
            await SaveStateUnsafeAsync(state);
        }
        finally
        {
            _lock.Release();
        }
    }

    private static CachedHabitItem? FindHabitItem(LocalStoreState state, Guid id)  // id var būt gan pagaidu, gan reāls
    {
        return state.Habits.FirstOrDefault(x => x.LocalHabitId == id || x.Habit.Id == id);
    }

    private async Task<LocalStoreState> LoadStateUnsafeAsync()  // lejupielādējam kešu no JSON uz LocalStoreState
    {
        if (!File.Exists(_filePath))
            return new LocalStoreState();

        var json = await File.ReadAllTextAsync(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new LocalStoreState();

        return JsonSerializer.Deserialize<LocalStoreState>(json, _jsonOptions) ?? new LocalStoreState();
    }

    private async Task SaveStateUnsafeAsync(LocalStoreState state)  // pārveidojam LocalStoreState uz JSON
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(state, _jsonOptions);
        await File.WriteAllTextAsync(_filePath, json);
    }

    private sealed class LocalStoreState  // viss kešs
    {
        public List<CachedHabitItem> Habits { get; set; } = [];
        public List<SyncQueueItem> Operations { get; set; } = [];
        public HashSet<Guid> PendingServerIdLocalIds { get; set; } = [];  // ieradumi, kuriem vajag atrast reālu ID serverī
        public Dictionary<Guid, Guid> ResolvedServerIds { get; set; } = [];  // atbilstība lokāls ID -> reāls ID
    }
}