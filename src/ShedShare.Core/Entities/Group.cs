namespace ShedShare.Core.Entities;

public class Group
{
  public int Id { get; set; }
  public required string Name { get; set; }
  public required string InviteCode { get; set; }
  public List<Membership> Memberships { get; set; } = [];
}