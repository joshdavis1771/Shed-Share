using System.Net;
using ShedShare.Api.Contracts;

namespace ShedShare.Api.Tests;

[Collection(ApiCollection.Name)]
public class GroupsTests(ShedShareApiFactory factory)
{
  [Fact]
  public async Task Creating_a_group_makes_you_a_member_with_an_invite_code()
  {
    var aroha = await factory.SignUpAsync("aroha");

    var response = await aroha.Client.PostJsonAsync("/api/groups", new CreateGroupRequest("Rata Street"));

    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    var group = await response.ReadAsync<GroupResponse>();
    Assert.Equal(8, group.InviteCode.Length);

    var mine = await aroha.Client.GetAsync<List<GroupResponse>>("/api/groups");
    Assert.Contains(mine, g => g.Id == group.Id);
  }

  [Fact]
  public async Task Joining_with_an_invite_code_adds_you_to_the_group()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var group = await (await aroha.Client.PostJsonAsync("/api/groups", new CreateGroupRequest("Rata Street")))
      .ReadAsync<GroupResponse>();

    // Typed in lower case with a stray space still works
    var response = await ben.Client.PostJsonAsync(
      "/api/groups/join", new JoinGroupRequest($" {group.InviteCode.ToLowerInvariant()}"));

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    var bens = await ben.Client.GetAsync<List<GroupResponse>>("/api/groups");
    Assert.Contains(bens, g => g.Id == group.Id);
  }

  [Fact]
  public async Task An_unknown_invite_code_is_404()
  {
    var ben = await factory.SignUpAsync("ben");

    var response = await ben.Client.PostJsonAsync("/api/groups/join", new JoinGroupRequest("ZZZZZZZZ"));

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    var problem = await response.ReadAsync<Problem>();
    Assert.Equal("No group has that invite code.", problem.Title);
  }

  [Fact]
  public async Task A_blank_group_name_is_a_validation_problem()
  {
    var aroha = await factory.SignUpAsync("aroha");

    var response = await aroha.Client.PostJsonAsync("/api/groups", new CreateGroupRequest(""));

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    var problem = await response.ReadAsync<Problem>();
    Assert.Contains(problem.Errors!.Keys, key => key.Equals("Name", StringComparison.OrdinalIgnoreCase));
  }
}
