using ShedShare.Infrastructure.Identity;

namespace ShedShare.Api.Contracts;

public record MeResponse(string Id, string Email, string DisplayName)
{
  public static MeResponse From(AppUser user) => new(
    user.Id,
    user.Email ?? "",
    string.IsNullOrEmpty(user.DisplayName) ? user.UserName ?? "" : user.DisplayName);
}

public record UpdateMeRequest(string DisplayName);
