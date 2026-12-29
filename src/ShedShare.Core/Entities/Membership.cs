namespace ShedShare.Core.Entities;

public enum MembershipRole
{
  Admin,
  Member
}

public class Membership
{
  public int GroupId {get; set; }
  public required string UserId { get; set; }
  public MembershipRole Role { get; set; } = MembershipRole.Member;
  public bool TrustedByDefault { get; set; }
}