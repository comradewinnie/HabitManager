using HabitManager.Models;

namespace HabitManager.Shared.Sync;

public interface ILocalHabitRepository  // saģenerēja MI
{
    // Lokālo ieradumu lasīšanai:
    Task<List<CachedHabitItem>> GetCachedHabitsAsync();
    Task<CachedHabitItem?> GetByLocalOrServerIdAsync(Guid id);

    // Lokālo ieradumu rakstīšanai:
    Task UpsertCachedHabitAsync(CachedHabitItem item);
    Task RemoveByLocalOrServerIdAsync(Guid id);
    Task AttachCompletionRecordAsync(Guid habitId, CompletionRecordDto record);

    // Pagaidu Id saistīšanai ar reālu lokālajā ieradumā:
    Task MarkHabitPendingServerIdAsync(Guid localHabitId);
    Task<Guid?> TryResolveServerHabitIdAsync(Guid localHabitId);

    // Sinhronizācijas rindas pārvaldīšanai:
    Task<List<SyncQueueItem>> GetPendingOperationsAsync();
    Task EnqueueAsync(SyncQueueItem item);
    Task RemoveOperationAsync(Guid operationId);
    Task MarkOperationFailedAsync(Guid operationId, string error);

    // Datu sinhronizācijai:
    Task ApplyRemoteHabitsAsync(IEnumerable<HabitDto> remoteHabits);
}