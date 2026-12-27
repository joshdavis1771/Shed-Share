using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using ShedShare.Api.Contracts;
using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;

namespace ShedShare.Api.Controllers;
[ApiController]
[Route("api/groups")]
public class GroupController(IGroupRepository groups) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IEnumerable<GroupResponse>>>GetAll()
  {
    var all = await groups.GetAllAsync();
    return Ok(all.Select(GroupResponse.Form));
  }

  [HttpGet("{id:int}")]
  public async Task<ActionResult<GroupResponse>> GetById(int id)
  {
    var group = await groups.GetByIdAsync(id);
    if (group is null) return NotFound();

    return GroupResponse.Form(group);
  }

  [HttpPost]
  public async Task<ActionResult<GroupResponse>> Create(CreateGroupRequest request)
  {
    var group = new Group { Name = request.Name.Trim() };
    await groups.AddAsync(group);

    return CreatedAtAction(nameof(GetById), new { id = group.Id }, GroupResponse.Form(group));
  }
}