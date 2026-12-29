namespace ShedShare.Core.Entities;

// A day the owner has the item themselves, so no one can have it overnight
public class BlockedDay
{
  public int ItemId { get; set; }
  public DateOnly Day { get; set; }
}
