using HabitManager.Models;
using HabitManager.Shared.Services;
using System.Text.Json;

namespace HabitManager.Shared.Sync;

public sealed class HabitSyncService(IHabitProvider hp, IUserService us, ILocalHabitRepository store)  // saģenerēja MI
{
    private readonly Dictionary<Guid, Guid> _resolvedHabitIds = [];  // saistām pagaidu Id ar reālu pēc izveides serverī

    public async Task<bool> TrySyncAsync()
    {
        _resolvedHabitIds.Clear();
        var blockedLocalHabitIds = new HashSet<Guid>();
        bool allSucceeded = true;  // paziņojumam UI
        string userId;
        try
        {
            userId = await us.GetCurrentUserIdAsync();
        }
        catch (InvalidOperationException)
        {
            allSucceeded = false;
            return allSucceeded;
        }

        // Lokālo izmaiņu SŪTĪŠANA uz serveri:
        List<SyncQueueItem> pending;
        try
        {
            pending = await store.GetPendingOperationsAsync();
        }
        catch (InvalidOperationException)
        {
            allSucceeded = false;
            pending = [];
        }

        foreach (var op in pending.OrderBy(x => x.CreatedAt))  // vispirms vecie
        {
            if (op.LocalHabitId.HasValue && op.OperationType != SyncOperationType.CreateHabit && blockedLocalHabitIds.Contains(op.LocalHabitId.Value))  // ja neizdevās izveidot ieradumu, citas operācijas ar šo ieradumu jāizlaiž
            {
                allSucceeded = false;
                continue;
            }

            try
            {
                await DispatchOperationAsync(op);
                await store.RemoveOperationAsync(op.OperationId);
            }
            catch (InvalidOperationException ex)
            {
                allSucceeded = false;
                await store.MarkOperationFailedAsync(op.OperationId, ex.Message);  // ja neizdevās izpildīt operāciju, atstājam to rindā

                if (op.OperationType == SyncOperationType.CreateHabit && op.LocalHabitId.HasValue)
                    blockedLocalHabitIds.Add(op.LocalHabitId.Value);
            }
        }

        // Datu SAŅEMŠANA no servera un keša atjaunošana:
        try
        {
            var remoteHabits = (await hp.GetUserHabitsAsync(userId)).ToList();
            await store.ApplyRemoteHabitsAsync(remoteHabits);
        }
        catch (InvalidOperationException)
        {
            allSucceeded = false;
        }

        return allSucceeded;
    }

    private async Task DispatchOperationAsync(SyncQueueItem op)  // visu operāciju realizācija
    {
        switch (op.OperationType)
        {
            case SyncOperationType.CreateHabit:
                {
                    var dto = DeserializeRequired<CreateHabitDto>(op.PayloadJson, op.OperationType);
                    await hp.CreateHabitAsync(dto);
                    if (op.LocalHabitId.HasValue)
                        await store.MarkHabitPendingServerIdAsync(op.LocalHabitId.Value);  // atzīmējam operāciju, lai atrastu šim ieradumam reālu Id
                    break;
                }

            case SyncOperationType.UpdateHabit:
                {
                    Guid targetHabitId = await ResolveServerHabitIdAsync(op);
                    var dto = DeserializeRequired<UpdateHabitDto>(op.PayloadJson, op.OperationType);
                    await hp.UpdateHabitAsync(targetHabitId, dto);
                    break;
                }

            case SyncOperationType.MarkHabitAsComplete:
                {
                    var dto = DeserializeRequired<MarkHabitAsCompleteDto>(op.PayloadJson, op.OperationType);
                    if (dto.HabitId == Guid.Empty || dto.HabitId == op.LocalHabitId)
                        dto.HabitId = = await ResolveServerHabitIdAsync(op);
                    await hp.MarkAsCompleteAsync(dto);
                    break;
                }

            case SyncOperationType.DeleteHabit:
                {
                    Guid targetHabitId = await ResolveServerHabitIdAsync(op);
                    await hp.DeleteHabitAsync(targetHabitId);
                    break;
                }

            case SyncOperationType.ToggleHabitStatus:
                {
                    Guid targetHabitId = await ResolveServerHabitIdAsync(op);
                    await hp.ToggleHabitStatusAsync(targetHabitId);
                    break;
                }
        }
    }

    private async Task<Guid> ResolveServerHabitIdAsync(SyncQueueItem op)
    {
        if (op.HabitId.HasValue && op.HabitId.Value != Guid.Empty)  // ja reāls Id ir zināms
            return op.HabitId.Value;

        if (op.LocalHabitId.HasValue)
        {
            if (_resolvedHabitIds.TryGetValue(op.LocalHabitId.Value, out Guid mappedId))  // ja jau atradām šim ieradumam reālu Id
                return mappedId;

            Guid? resolvedFromStore = await store.TryResolveServerHabitIdAsync(op.LocalHabitId.Value);  // ja iepriekš neatradām
            if (resolvedFromStore.HasValue && resolvedFromStore.Value != Guid.Empty)
            {
                _resolvedHabitIds[op.LocalHabitId.Value] = resolvedFromStore.Value;
                return resolvedFromStore.Value;
            }
        }

        throw new InvalidOperationException($"Cannot resolve server HabitId for operation #{op.OperationId}.");
    }

    private static T DeserializeRequired<T>(string? json, SyncOperationType opType)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidOperationException($"PayloadJson is empty for {opType}.");

        return JsonSerializer.Deserialize<T>(json) ?? throw new InvalidOperationException($"Failed to deserialize {typeof(T).Name} for {opType}.");
    }
}