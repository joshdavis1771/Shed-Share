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
  IGroupRepository groups,
  BookingService bookingService,
  ICurrentUser currentUser) : ControllerBase
{
  [HttpGet("groups/{groupId:int}/items")]
  public async Task<ActionResult<IEnumerable<ItemResponse>>> GetForGroup(
    int groupId, [FromQuery] string? category)
  {
    if (await groups.GetByIdAsync(groupId) is null) return NotFound();
    var list = await items.GetByGroupAsync(groupId, category);
    return Ok(list.Select(ItemResponse.From));
  }

  [HttpPost("groups/{groupId:int}/items")]
  public async Task<ActionResult<ItemResponse>> Create(int groupId, CreateItemRequest request)
  {
    if (await groups.GetByIdAsync(groupId) is null) return NotFound();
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
    return CreatedAtAction (nameof(GetById), new { id = item.Id }, ItemResponse.From(item));
  }

  [HttpGet("items/{id:int}")]
  public async Task<ActionResult<ItemResponse>> GetById(int id)
  {
    var item = await items.GetByIdAsync(id);
    if (item is null) return NotFound();
    return ItemResponse.From(item);
  }

  [HttpPut("items/{id:int}")]
  public async Task<ActionResult<ItemResponse>> Update(int id, UpdateItemRequest request)
  {
    var item = await items.GetByIdAsync(id);
    if (item is null) return NotFound();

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
    var item = await items.GetByIdAsync(id);
    if (item is null) return NotFound();
    await items.DeleteAsync(item);
    return NoContent();
  }

  [HttpGet("items/{id:int}/availability")]
  public async Task<ActionResult<AvailabilityResponse>> GetAvailability(
    int id, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
  {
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
