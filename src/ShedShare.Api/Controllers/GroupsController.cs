using Microsoft.AspNetCore.Mvc;
using ShedShare.Api.Auth;
using ShedShare.Api.Contracts;
using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;
using ShedShare.Core.Services;

namespace ShedShare.Api.Controllers;

[ApiController]
[Route("api/groups")]
public class GroupsController(
  IGroupRepository groups,
  IMembershipRepository memberships,
  ICurrentUser currentUser) : ControllerBase
{
  // Only the groups you're a member of
  [HttpGet]
  public async Task<ActionResult<IEnumerable<GroupResponse>>> GetMine()
  {
    var mine = await groups.GetForUserAsync(currentUser.Id);
    return Ok(mine.Select(GroupResponse.From));
  }

  [HttpGet("{id:int}")]
  public async Task<ActionResult<GroupResponse>> GetById(int id)
  {
    var group = await groups.GetByIdAsync(id);
    if (group is null) return NotFound();
    return GroupResponse.From(group);
  }

  // Whoever creates the group is its admin
  [HttpPost]
  public async Task<ActionResult<GroupResponse>> Create(CreateGroupRequest request)
  {
    var group = new Group
    {
      Name = request.Name.Trim(),
      InviteCode = await NewInviteCodeAsync(),
    };
    group.Memberships.Add(new Membership
    {
      UserId = currentUser.Id,
      Role = MembershipRole.Admin,
    });

    await groups.AddAsync(group);
    return CreatedAtAction(nameof(GetById), new { id = group.Id }, GroupResponse.From(group));
  }

  [HttpPost("join")]
  public async Task<ActionResult<GroupResponse>> Join(JoinGroupRequest request)
  {
    var group = await groups.GetByInviteCodeAsync(InviteCode.Normalise(request.InviteCode));
    if (group is null)
    {
      return Problem(statusCode: StatusCodes.Status404NotFound, title: "No group has that invite code.");
    }

    // Joining twice is harmless: you just get the group back
    if (await memberships.GetAsync(group.Id, currentUser.Id) is null)
    {
      await memberships.AddAsync(new Membership { GroupId = group.Id, UserId = currentUser.Id });
    }

    return GroupResponse.From(group);
  }

  private async Task<string> NewInviteCodeAsync()
  {
    string code;
    do
    {
      code = InviteCode.Create();
    }
    while (await groups.InviteCodeExistsAsync(code));
    return code;
  }
}
