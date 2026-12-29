using System.Security.Claims;

namespace ShedShare.Api.Auth;

// The signed-in user's id, read from the bearer token
public class ClaimsCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
  public string Id =>
    accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
    ?? throw new InvalidOperationException("No signed-in user. Is the endpoint missing RequireAuthorization?");
}
