namespace ShedShare.Core.Entities;

public class Item
{
  public int Id { get; set; }
  public int GroupId { get; set; }
  public required string OwnerId { get; set; }
  public required string Name { get; set; }
  public required string Category { get; set; }
  public string? Notes { get; set; }
  public int MaxDays { get; set; } = 7;
  public bool AutoApprove { get; set; }
}