using ShedShare.Core.Entities;

namespace ShedShare.Api.Contracts;

public record CreateGroupRequest(string Name);
public record GroupResponse(int Id, string Name)
{
  public static GroupResponse Form(Group group) => new(group.Id, group.Name);
}