using Microsoft.AspNetCore.Identity;

namespace ShedShare.Infrastructure.Identity;

public class AppUser : IdentityUser
{
  public string DisplayName { get; set; } = "";
}
