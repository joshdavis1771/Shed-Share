using Microsoft.AspNetCore.Mvc;
using ShedShare.Api.Auth;
using ShedShare.Api.Contracts;
using ShedShare.Core.Entities;
using ShedShare.Core.Exceptions;
using ShedShare.Core.Repositories;
using ShedShare.Core.Services;

namespace ShedShare.Api.Controllers;

[ApiController]
[Route("api/groups")]
public class GroupsController(
  IGroupRepository groups,
  IMembershipRepository memberships,
  IUserDirectory users,
  AccessService access,
  ICurrentUser currentUser) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IEnumerable<GroupResponse>>> GetMine()
  {
    var mine = await groups.GetForUserAsync(currentUser.Id);
    return Ok(mine.Select(GroupResponse.From));
  }

  [HttpGet("{id:int}")]
  public async Task<ActionResult<GroupResponse>> GetById(int id)
  {
    await access.EnsureMemberAsync(id, currentUser.Id);

    var group = await groups.GetByIdAsync(id);
    if (group is null) return NotFound();

    return GroupResponse.From(group);
  }

  [HttpPost]
  public async Task<ActionResult<GroupResponse>> Create(CreateGroupRequest request)
  {
    var group = new Group
    {
      Name = request.Name.Trim(),
      InviteCode = await NewInviteCodeAsync(),
    };
    group.Memberships.Add(new Membership { UserId = currentUser.Id, Role = MembershipRole.Admin });
    await groups.AddAsync(group);

    return CreatedAtAction(nameof(GetById), new { id = group.Id }, GroupResponse.From(group));
  }

  [HttpPost("join")]
  public async Task<ActionResult<GroupResponse>> Join(JoinGroupRequest request)
  {
    var group = await groups.GetByInviteCodeAsync(InviteCode.Normalise(request.InviteCode))
      ?? throw ShedShareException.NotFound("No group has that invite code.");

    if (await memberships.GetAsync(group.Id, currentUser.Id) is null)
    {
      await memberships.AddAsync(new Membership { GroupId = group.Id, UserId = currentUser.Id });
    }

    return GroupResponse.From(group);
  }

  [HttpGet("{id:int}/members")]
  public async Task<ActionResult<IEnumerable<MemberResponse>>> GetMembers(int id)
  {
    await access.EnsureMemberAsync(id, currentUser.Id);

    var list = await memberships.GetForGroupAsync(id);
    var names = await users.GetDisplayNamesAsync(list.Select(m => m.UserId));

    return Ok(list
      .Select(m => new MemberResponse(m.UserId, names.GetValueOrDefault(m.UserId, "Unknown"), m.Role, m.TrustedByDefault))
      .OrderBy(m => m.DisplayName));
  }

  // Admins mark people as trusted, so items with auto-approve approve them straight away
  [HttpPut("{id:int}/members/{userId}")]
  public async Task<IActionResult> UpdateMember(int id, string userId, UpdateMemberRequest request)
  {
    await access.EnsureAdminAsync(id, currentUser.Id);

    var membership = await memberships.GetAsync(id, userId)
      ?? throw ShedShareException.NotFound("That person isn't in this group.");
    membership.TrustedByDefault = request.TrustedByDefault;
    await memberships.UpdateAsync(membership);

    return NoContent();
  }

  [HttpDelete("{id:int}/members/{userId}")]
  public async Task<IActionResult> RemoveMember(int id, string userId)
  {
    await access.EnsureAdminAsync(id, currentUser.Id);
    if (userId == currentUser.Id)
    {
      throw ShedShareException.BadRequest("Admins can't remove themselves.");
    }

    var membership = await memberships.GetAsync(id, userId)
      ?? throw ShedShareException.NotFound("That person isn't in this group.");
    await memberships.RemoveAsync(membership);

    return NoContent();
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
