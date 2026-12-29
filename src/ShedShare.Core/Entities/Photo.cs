namespace ShedShare.Core.Entities;

public class Photo
{
  public int Id { get; set; }
  public int ItemId { get; set; }
  public required string BlobPath { get; set; }
}
