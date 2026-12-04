namespace HabitManager.Shared.Sync;

public sealed class SyncQueueItem  // saģenerēja MI
{
    public Guid OperationId { get; set; } = Guid.NewGuid();
    public SyncOperationType OperationType { get; set; }
    public Guid? HabitId { get; set; }  // reāls ID, ja ieradums eksistē
    public Guid? LocalHabitId { get; set; }  // lokāls ID, ja ieradums tika izveidots bezsaistē
    public string? PayloadJson { get; set; }  // DTO, kuri nepieciešami operācijām
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}