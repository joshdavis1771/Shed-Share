using Microsoft.AspNetCore.Mvc;
using ShedShare.Core.Records;
using ShedShare.Core.Repositories;

namespace ShedShare.Api.Controllers;

[ApiController]
[Route("api/members")]
public class MembersController(IBookingRepository bookings, TimeProvider clock) : ControllerBase
{
  [HttpGet("{id}/record")]
  public async Task<ActionResult<LendingRecord>> GetRecord(string id)
  {
    var theirs = await bookings.GetByBorrowerAsync(id);
    return LendingRecord.For(id, theirs, clock.LocalTimeZone);
  }
}
