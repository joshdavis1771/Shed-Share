using Microsoft.AspNetCore.Mvc;
using ShedShare.Api.Auth;
using ShedShare.Core.Records;
using ShedShare.Core.Repositories;
using ShedShare.Core.Services;

namespace ShedShare.Api.Controllers;

[ApiController]
[Route("api/members")]
public class MembersController(
  IBookingRepository bookings,
  AccessService access,
  ICurrentUser currentUser,
  TimeProvider clock) : ControllerBase
{
  [HttpGet("{id}/record")]
  public async Task<ActionResult<LendingRecord>> GetRecord(string id)
  {
    await access.EnsureShareAGroupAsync(currentUser.Id, id);

    var theirs = await bookings.GetByBorrowerAsync(id);
    return LendingRecord.For(id, theirs, clock.LocalTimeZone);
  }
}
