using ShedShare.Core.Entities;
namespace ShedShare.Api.Contracts;

public record CreateItemRequest(
  string Name,
  string Category,
  string? Notes,
  int MaxDays,
  bool AutoApprove
);

public record UpdateItemRequest(
  string Name,
  string Category,
  string? Notes,
  int MaxDays,
  bool AutoApprove
);

public record ItemResponse(
  int Id,
  int GroupId,
  string OwnerId,
  string Name,
  string Category,
  string? Notes,
  int MaxDays,
  bool AutoApprove
)
{
  public static ItemResponse From(Item item) => new(
    item.Id, item.GroupId, item.OwnerId, item.Name,
    item.Category, item.Notes, item.MaxDays, item.AutoApprove
  );
}