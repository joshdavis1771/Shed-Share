using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ShedShare.Api.Auth;
using ShedShare.Api.Contracts;
using ShedShare.Api.Views;
using ShedShare.Core.Repositories;
using ShedShare.Infrastructure.Identity;

namespace ShedShare.Api.Controllers;

[ApiController]
[Route("api/me")]
public class MeController(
  UserManager<AppUser> users,
  IBookingRepository bookings,
  BookingViews views,
  ICurrentUser currentUser) : ControllerBase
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

  // Things I'm borrowing
  [HttpGet("bookings")]
  public async Task<ActionResult<IEnumerable<BookingDetailResponse>>> GetMyBookings() =>
    Ok(await views.DescribeAsync(await bookings.GetByBorrowerAsync(currentUser.Id)));

  // Requests for things I own
  [HttpGet("lending")]
  public async Task<ActionResult<IEnumerable<BookingDetailResponse>>> GetMyLending() =>
    Ok(await views.DescribeAsync(await bookings.GetForOwnerAsync(currentUser.Id)));
}
