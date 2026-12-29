using ShedShare.Core.Entities;

namespace ShedShare.Api.Contracts;

public record CreateGroupRequest(string Name);

public record JoinGroupRequest(string InviteCode);

public record GroupResponse(int Id, string Name, string InviteCode)
{
  public static GroupResponse From(Group group) => new(group.Id, group.Name, group.InviteCode);
}
