using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ShedShare.Api.Auth;
using ShedShare.Api.Contracts;
using ShedShare.Infrastructure.Identity;

namespace ShedShare.Api.Controllers;

[ApiController]
[Route("api/me")]
public class MeController(UserManager<AppUser> users, ICurrentUser currentUser) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<MeResponse>> Get()
  {
    var user = await users.FindByIdAsync(currentUser.Id);
    if (user is null) return NotFound();

    return MeResponse.From(user);
  }

  [HttpPut]
  public async Task<ActionResult<MeResponse>> Update(UpdateMeRequest request)
  {
    var user = await users.FindByIdAsync(currentUser.Id);
    if (user is null) return NotFound();

    user.DisplayName = request.DisplayName.Trim();
    await users.UpdateAsync(user);
    return MeResponse.From(user);
  }
}
