using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using ShedShare.Api.Contracts;
using ShedShare.Core.Services;
using ShedShare.Core.Time;

namespace ShedShare.Api.Tests;

public record TestUser(string Id, HttpClient Client);

// Enough of ProblemDetails to check in tests
public record Problem(string? Title, int? Status, Dictionary<string, string[]>? Errors);

public static class TestApi
{
  public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
  {
    Converters = { new JsonStringEnumConverter() },
  };

  // Registers a real account, signs in, and sends the bearer token on every request
  public static async Task<TestUser> SignUpAsync(this ShedShareApiFactory factory, string name)
  {
    var email = $"{name}-{Guid.NewGuid():N}@example.com";
    const string password = "Test-passw0rd";
    var client = factory.CreateClient();

    (await client.PostJsonAsync("/api/auth/register", new { email, password })).EnsureSuccessStatusCode();

    var login = await client.PostJsonAsync("/api/auth/login", new { email, password });
    login.EnsureSuccessStatusCode();
    var tokens = await login.ReadAsync<TokenResponse>();
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

    var me = await client.GetAsync<MeResponse>("/api/me");
    return new TestUser(me.Id, client);
  }

  private record TokenResponse(string AccessToken);

  public static DateOnly Today(this ShedShareApiFactory factory) => factory.Clock.Today();

  public static Task<HttpResponseMessage> PostJsonAsync(this HttpClient client, string url, object? body = null) =>
    client.PostAsJsonAsync(url, body ?? new { }, Json);

  public static async Task<T> ReadAsync<T>(this HttpResponseMessage response) =>
    (await response.Content.ReadFromJsonAsync<T>(Json))!;

  public static async Task<T> GetAsync<T>(this HttpClient client, string url) =>
    (await client.GetFromJsonAsync<T>(url, Json))!;

  // A group owned by 'owner', with 'members' joined, and one item belonging to the owner
  public static async Task<(GroupResponse Group, ItemResponse Item)> GroupWithItemAsync(
    this ShedShareApiFactory factory, TestUser owner, TestUser[] members, int maxDays = 3, bool autoApprove = false)
  {
    var groupResponse = await owner.Client.PostJsonAsync("/api/groups", new CreateGroupRequest("Test Street"));
    groupResponse.EnsureSuccessStatusCode();
    var group = await groupResponse.ReadAsync<GroupResponse>();

    foreach (var member in members)
    {
      var join = await member.Client.PostJsonAsync("/api/groups/join", new JoinGroupRequest(group.InviteCode));
      join.EnsureSuccessStatusCode();
    }

    var itemResponse = await owner.Client.PostJsonAsync(
      $"/api/groups/{group.Id}/items", new CreateItemRequest("Ladder", "Ladders", null, maxDays, autoApprove));
    itemResponse.EnsureSuccessStatusCode();

    return (group, await itemResponse.ReadAsync<ItemResponse>());
  }

  public static Task<HttpResponseMessage> RequestBookingAsync(
    this TestUser user, int itemId, DateOnly start, DateOnly end) =>
    user.Client.PostJsonAsync($"/api/items/{itemId}/bookings", new CreateBookingRequest(start, end));

  public static async Task RunSweepAsync(this ShedShareApiFactory factory)
  {
    using var scope = factory.Services.CreateScope();
    var sweep = scope.ServiceProvider.GetRequiredService<SweepService>();
    await sweep.MarkOverdueAsync();
    await sweep.ExpireOffersAsync();
  }
}
