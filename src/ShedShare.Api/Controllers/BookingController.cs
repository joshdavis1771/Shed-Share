using Microsoft.AspNetCore.Mvc;
using ShedShare.Api.Auth;
using ShedShare.Api.Contracts;
using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;
namespace ShedShare.Api.Controllers;

[ApiController]
[Route("api")]
public class BookingController(
  IBookingRepository bookings,
  IItemRepository items,
  ICurrentUser currentUser) : ControllerBase
{
  [HttpGet("item/{itemId}")]
  public async Task<ActionResult<IEnumerable<BookingResponse>>> GetForItem(int itemId)
  {
    if (await items.GetByIdAsync(itemId) is null) return NotFound();

    var list = await bookings.GetByItemAsync(itemId);
    return Ok(list.Select(BookingResponse.From));
  }
  [HttpPost("items/{itemId:int}/bookings")]
  public async Task<ActionResult<BookingResponse>> Create(int itemId, CreateBookingRequest request)
  {
    var item = await items.GetByIdAsync(itemId);
    if (item is null) return NotFound();
    if (request.EndDate <= request.StartDate)
    {
      return Problem(
        statusCode: StatusCodes.Status400BadRequest,
        title: "The return day must be after pick-up day.");
    }

    var booking = new Booking
    {
      ItemId = itemId,
      BorrowerId = currentUser.Id,
      StartDate = request.StartDate,
      EndDate = request.EndDate,
    };
    await bookings.AddAsync(booking);

    return CreatedAtAction(nameof(GetById), new { id = booking.Id},
  BookingResponse.From(booking));
  }

  [HttpGet("booking/{id:int}")]
  public async Task<ActionResult<BookingResponse>> GetById(int id)
  {
    var booking = await bookings.GetByIdAsync(id);
    if (booking is null) return NotFound();
    return BookingResponse.From(booking);
  }
}