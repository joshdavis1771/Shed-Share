namespace ShedShare.Api.Auth;

// Temporary stand-in for real sign-in: the caller says who they are in an
// X-User-Id header. Stage 6 replaces this with the signed-in user's id.
public class HeaderCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
  public const string HeaderName = "X-User-Id";

  public string Id
  {
    get
    {
      var id = accessor.HttpContext?.Request.Headers[HeaderName].ToString();
      return string.IsNullOrWhiteSpace(id) ? "demo" : id.Trim();
    }
  }
}
