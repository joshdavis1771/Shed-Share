using Microsoft.AspNetCore.Mvc;
using ShedShare.Api.Auth;
using ShedShare.Api.Contracts;
using ShedShare.Api.Views;
using ShedShare.Core.Photos;
using ShedShare.Core.Repositories;
using ShedShare.Core.Services;

namespace ShedShare.Api.Controllers;

[ApiController]
[Route("api")]
public class BookingsController(
  IBookingRepository bookings,
  IHandoverRepository handovers,
  IPhotoStorage storage,
  AccessService access,
  BookingViews views,
  BookingService bookingService,
  ICurrentUser currentUser) : ControllerBase
{
  [HttpGet("items/{itemId:int}/bookings")]
  public async Task<ActionResult<IEnumerable<BookingDetailResponse>>> GetForItem(int itemId)
  {
    await access.EnsureCanSeeItemAsync(itemId, currentUser.Id);

    var list = await bookings.GetByItemAsync(itemId);
    return Ok(await views.DescribeAsync(list));
  }

  [HttpPost("items/{itemId:int}/bookings")]
  public async Task<ActionResult<BookingResponse>> Create(int itemId, CreateBookingRequest request)
  {
    await access.EnsureCanSeeItemAsync(itemId, currentUser.Id);

    var booking = await bookingService.RequestAsync(itemId, currentUser.Id, request.StartDate, request.EndDate);
    return CreatedAtAction(nameof(GetById), new { id = booking.Id }, BookingResponse.From(booking));
  }

  [HttpGet("bookings/{id:int}")]
  public async Task<ActionResult<BookingDetailResponse>> GetById(int id)
  {
    var booking = await access.EnsureCanSeeBookingAsync(id, currentUser.Id);
    return (await views.DescribeAsync([booking]))[0];
  }

  [HttpPost("bookings/{id:int}/approve")]
  public async Task<ActionResult<BookingResponse>> Approve(int id) =>
    BookingResponse.From(await bookingService.ApproveAsync(id, currentUser.Id));

  [HttpPost("bookings/{id:int}/decline")]
  public async Task<ActionResult<BookingResponse>> Decline(int id) =>
    BookingResponse.From(await bookingService.DeclineAsync(id, currentUser.Id));

  [HttpPost("bookings/{id:int}/cancel")]
  public async Task<ActionResult<BookingResponse>> Cancel(int id) =>
    BookingResponse.From(await bookingService.CancelAsync(id, currentUser.Id));

  [HttpPost("bookings/{id:int}/handover")]
  public async Task<ActionResult<HandoverResponse>> ConfirmHandover(int id, HandoverRequest request)
  {
    var handover = await bookingService.ConfirmHandoverAsync(
      id, currentUser.Id, request.Kind, request.Note, request.PhotoBlobPath);
    return HandoverResponse.From(handover, await PhotoUrlAsync(handover.PhotoBlobPath));
  }

  [HttpGet("bookings/{id:int}/handovers")]
  public async Task<ActionResult<IEnumerable<HandoverResponse>>> GetHandovers(int id)
  {
    await access.EnsureCanSeeBookingAsync(id, currentUser.Id);

    var list = await handovers.GetForBookingAsync(id);
    var links = await storage.CreateReadLinksAsync(list.Where(h => h.PhotoBlobPath is not null).Select(h => h.PhotoBlobPath!));
    return Ok(list.Select(h => HandoverResponse.From(
      h, h.PhotoBlobPath is null ? null : links[h.PhotoBlobPath])));
  }

  private async Task<Uri?> PhotoUrlAsync(string? blobPath) =>
    blobPath is null ? null : (await storage.CreateReadLinksAsync([blobPath]))[blobPath];

  [HttpPost("bookings/{id:int}/extend")]
  public async Task<ActionResult<BookingResponse>> Extend(int id, ExtendBookingRequest request) =>
    BookingResponse.From(await bookingService.ExtendAsync(id, currentUser.Id, request.NewEndDate));
}
