using System.Net;
using System.Net.Http.Json;
using ShedShare.Api.Contracts;
using ShedShare.Core.Records;

namespace ShedShare.Api.Tests;

[Collection(ApiCollection.Name)]
public class AccessTests(ShedShareApiFactory factory)
{
  [Fact]
  public async Task Requests_without_a_token_are_401()
  {
    var anonymous = factory.CreateClient();

    var response = await anonymous.GetAsync("/api/groups");

    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
  }

  [Fact]
  public async Task A_non_member_cannot_see_a_groups_items()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var outsider = await factory.SignUpAsync("outsider");
    var (group, item) = await factory.GroupWithItemAsync(aroha, []);

    var list = await outsider.Client.GetAsync($"/api/groups/{group.Id}/items");
    var single = await outsider.Client.GetAsync($"/api/items/{item.Id}");

    Assert.Equal(HttpStatusCode.Forbidden, list.StatusCode);
    Assert.Equal(HttpStatusCode.Forbidden, single.StatusCode);
  }

  [Fact]
  public async Task A_non_member_cannot_book()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var outsider = await factory.SignUpAsync("outsider");
    var (_, item) = await factory.GroupWithItemAsync(aroha, []);
    var start = factory.Today().AddDays(3);

    var response = await outsider.RequestBookingAsync(item.Id, start, start.AddDays(1));

    Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
  }

  [Fact]
  public async Task Only_the_owner_can_edit_an_item_but_an_admin_can_remove_it()
  {
    var aroha = await factory.SignUpAsync("aroha"); // admin
    var ben = await factory.SignUpAsync("ben");
    var (group, _) = await factory.GroupWithItemAsync(aroha, [ben]);
    var bensItem = await (await ben.Client.PostJsonAsync(
        $"/api/groups/{group.Id}/items", new CreateItemRequest("Drill", "Tools", null, 2, false)))
      .ReadAsync<ItemResponse>();

    var edit = await aroha.Client.PutAsJsonAsync(
      $"/api/items/{bensItem.Id}", new UpdateItemRequest("Mine now", "Tools", null, 2, false), TestApi.Json);
    var remove = await aroha.Client.DeleteAsync($"/api/items/{bensItem.Id}");

    Assert.Equal(HttpStatusCode.Forbidden, edit.StatusCode);
    Assert.Equal(HttpStatusCode.NoContent, remove.StatusCode);
  }

  [Fact]
  public async Task You_can_only_see_the_records_of_people_in_your_groups()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var outsider = await factory.SignUpAsync("outsider");
    await factory.GroupWithItemAsync(aroha, [ben]);

    var shared = await aroha.Client.GetAsync($"/api/members/{ben.Id}/record");
    var stranger = await outsider.Client.GetAsync($"/api/members/{ben.Id}/record");

    Assert.Equal(HttpStatusCode.OK, shared.StatusCode);
    Assert.Equal(0, (await shared.ReadAsync<LendingRecord>()).Borrowed);
    Assert.Equal(HttpStatusCode.Forbidden, stranger.StatusCode);
  }
}
