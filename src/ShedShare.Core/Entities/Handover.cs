namespace ShedShare.Core.Entities;

public enum HandoverKind
{
  PickUp,
  Return
}

public class Handover
{
  public int Id { get; set; }
  public int BookingId { get; set; }
  public HandoverKind Kind { get; set; }
  public string? Note { get; set; }
  public string? PhotoBlobPath { get; set; }
  public bool OwnerConfirmed { get; set; }
  public bool BorrowerConfirmed { get; set; }

  public bool IsComplete => OwnerConfirmed && BorrowerConfirmed;

  // Both people can add a note; the second one is added on a new line
  public void AddNote(string? note)
  {
    if (string.IsNullOrWhiteSpace(note)) return;

    Note = string.IsNullOrEmpty(Note) ? note.Trim() : $"{Note}\n{note.Trim()}";
  }
}
