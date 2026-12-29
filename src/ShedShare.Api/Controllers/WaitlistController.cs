using Microsoft.AspNetCore.Mvc;
using ShedShare.Api.Auth;
using ShedShare.Api.Contracts;
using ShedShare.Core.Repositories;
using ShedShare.Core.Services;

namespace ShedShare.Api.Controllers;

[ApiController]
[Route("api/items/{itemId:int}/waitlist")]
public class WaitlistController(
  IWaitlistRepository waitlist,
  WaitlistService waitlistService,
  BookingService bookingService,
  AccessService access,
  ICurrentUser currentUser,
  TimeProvider clock) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IEnumerable<WaitlistEntryResponse>>> GetAll(int itemId)
  {
    await access.EnsureCanSeeItemAsync(itemId, currentUser.Id);

    var now = clock.GetUtcNow();
    var entries = await waitlist.GetForItemAsync(itemId);
    return Ok(entries.Select(e => WaitlistEntryResponse.From(e, now)));
  }

  [HttpPost]
  public async Task<ActionResult<WaitlistEntryResponse>> Join(int itemId, JoinWaitlistRequest request)
  {
    await access.EnsureCanSeeItemAsync(itemId, currentUser.Id);

    var entry = await waitlistService.JoinAsync(itemId, currentUser.Id, request.StartDate, request.EndDate);
    return StatusCode(StatusCodes.Status201Created, WaitlistEntryResponse.From(entry, clock.GetUtcNow()));
  }

  [HttpDelete]
  public async Task<IActionResult> Leave(int itemId)
  {
    await waitlistService.LeaveAsync(itemId, currentUser.Id);
    return NoContent();
  }

  [HttpPost("claim")]
  public async Task<ActionResult<BookingResponse>> Claim(int itemId)
  {
    await access.EnsureCanSeeItemAsync(itemId, currentUser.Id);

    var booking = await bookingService.ClaimOfferAsync(itemId, currentUser.Id);
    return CreatedAtAction(
      nameof(BookingsController.GetById), "Bookings", new { id = booking.Id }, BookingResponse.From(booking));
  }
}
