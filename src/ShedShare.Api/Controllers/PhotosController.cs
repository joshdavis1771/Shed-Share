using Microsoft.AspNetCore.Mvc;
using ShedShare.Api.Auth;
using ShedShare.Api.Contracts;
using ShedShare.Core.Entities;
using ShedShare.Core.Exceptions;
using ShedShare.Core.Photos;
using ShedShare.Core.Repositories;
using ShedShare.Core.Services;

namespace ShedShare.Api.Controllers;

[ApiController]
[Route("api")]
public class PhotosController(
  IItemRepository items,
  IPhotoStorage storage,
  AccessService access,
  ICurrentUser currentUser) : ControllerBase
{
  // Step 1: the owner asks for a link, then the browser PUTs the file to it
  [HttpPost("items/{id:int}/photos/upload-link")]
  public async Task<ActionResult<UploadLinkResponse>> CreateItemUploadLink(int id, UploadLinkRequest request)
  {
    await access.EnsureOwnerAsync(id, currentUser.Id);

    var link = await storage.CreateUploadLinkAsync(PhotoPaths.ForItem(id, request.FileName));
    return UploadLinkResponse.From(link);
  }

  // Step 2: once uploaded, the owner attaches it to the item
  [HttpPost("items/{id:int}/photos")]
  public async Task<ActionResult<PhotoResponse>> AddItemPhoto(int id, AddPhotoRequest request)
  {
    await access.EnsureOwnerAsync(id, currentUser.Id);
    if (!PhotoPaths.BelongsToItem(request.BlobPath, id))
    {
      throw ShedShareException.BadRequest("That photo wasn't uploaded for this item.");
    }

    var photo = new Photo { ItemId = id, BlobPath = request.BlobPath };
    await items.AddPhotoAsync(photo);

    var links = await storage.CreateReadLinksAsync([photo.BlobPath]);
    return StatusCode(StatusCodes.Status201Created, new PhotoResponse(photo.Id, links[photo.BlobPath]));
  }

  [HttpGet("items/{id:int}/photos")]
  public async Task<ActionResult<IEnumerable<PhotoResponse>>> GetItemPhotos(int id)
  {
    await access.EnsureCanSeeItemAsync(id, currentUser.Id);

    var photos = await items.GetPhotosAsync(id);
    var links = await storage.CreateReadLinksAsync(photos.Select(p => p.BlobPath));
    return Ok(photos.Select(p => new PhotoResponse(p.Id, links[p.BlobPath])));
  }

  // A condition photo for a hand-over, from the owner or the borrower
  [HttpPost("bookings/{id:int}/handover/upload-link")]
  public async Task<ActionResult<UploadLinkResponse>> CreateHandoverUploadLink(int id, UploadLinkRequest request)
  {
    var booking = await access.EnsureCanSeeBookingAsync(id, currentUser.Id);
    var item = await access.EnsureCanSeeItemAsync(booking.ItemId, currentUser.Id);
    if (booking.BorrowerId != currentUser.Id && item.OwnerId != currentUser.Id)
    {
      throw ShedShareException.Forbidden("Only the owner and the borrower can add hand-over photos.");
    }

    var link = await storage.CreateUploadLinkAsync(PhotoPaths.ForBooking(id, request.FileName));
    return UploadLinkResponse.From(link);
  }
}
