using Microsoft.AspNetCore.Mvc;
using ShedShare.Api.Auth;
using ShedShare.Api.Contracts;
using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;
using ShedShare.Core.Services;

namespace ShedShare.Api.Controllers;

[ApiController]
[Route("api")]
public class ItemsController(
  IItemRepository items,
  AccessService access,
  BookingService bookingService,
  ICurrentUser currentUser) : ControllerBase
{
  [HttpGet("groups/{groupId:int}/items")]
  public async Task<ActionResult<IEnumerable<ItemResponse>>> GetForGroup(
    int groupId,
    [FromQuery] string? category,
    [FromQuery] DateOnly? freeFrom,
    [FromQuery] DateOnly? freeTo)
  {
    await access.EnsureMemberAsync(groupId, currentUser.Id);

    var list = await items.GetByGroupAsync(groupId, category);
    if (freeFrom is { } from && freeTo is { } to)
    {
      list = await bookingService.WhichAreFreeAsync(list, from, to);
    }

    return Ok(list.Select(ItemResponse.From));
  }

  [HttpPost("groups/{groupId:int}/items")]
  public async Task<ActionResult<ItemResponse>> Create(int groupId, CreateItemRequest request)
  {
    await access.EnsureMemberAsync(groupId, currentUser.Id);

    var item = new Item
    {
      GroupId = groupId,
      OwnerId = currentUser.Id,
      Name = request.Name.Trim(),
      Category = request.Category.Trim(),
      Notes = request.Notes,
      MaxDays = request.MaxDays,
      AutoApprove = request.AutoApprove,
    };
    await items.AddAsync(item);

    return CreatedAtAction(nameof(GetById), new { id = item.Id }, ItemResponse.From(item));
  }

  [HttpGet("items/{id:int}")]
  public async Task<ActionResult<ItemResponse>> GetById(int id) =>
    ItemResponse.From(await access.EnsureCanSeeItemAsync(id, currentUser.Id));

  [HttpPut("items/{id:int}")]
  public async Task<ActionResult<ItemResponse>> Update(int id, UpdateItemRequest request)
  {
    var item = await access.EnsureOwnerAsync(id, currentUser.Id);

    item.Name = request.Name.Trim();
    item.Category = request.Category.Trim();
    item.Notes = request.Notes;
    item.MaxDays = request.MaxDays;
    item.AutoApprove = request.AutoApprove;
    await items.UpdateAsync(item);

    return ItemResponse.From(item);
  }

  [HttpDelete("items/{id:int}")]
  public async Task<IActionResult> Delete(int id)
  {
    var item = await access.EnsureCanRemoveItemAsync(id, currentUser.Id);

    await items.DeleteAsync(item);
    return NoContent();
  }

  [HttpGet("items/{id:int}/availability")]
  public async Task<ActionResult<AvailabilityResponse>> GetAvailability(
    int id, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
  {
    await access.EnsureCanSeeItemAsync(id, currentUser.Id);

    var days = await bookingService.GetCalendarAsync(id, from, to);
    return new AvailabilityResponse(id, days);
  }

  [HttpPost("items/{id:int}/blocked-days")]
  public async Task<IActionResult> BlockDay(int id, BlockDayRequest request)
  {
    await bookingService.BlockDayAsync(id, currentUser.Id, request.Day);
    return NoContent();
  }
  [HttpDelete("items/{id:int}/blocked-days/{day}")]
  public async Task<IActionResult> UnblockDay(int id, DateOnly day)
  {
    await bookingService.UnblockDayAsync(id, currentUser.Id, day);
    return NoContent();
  }
}
