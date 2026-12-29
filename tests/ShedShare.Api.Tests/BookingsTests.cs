using System.Net;
using ShedShare.Api.Contracts;
using ShedShare.Core.Entities;

namespace ShedShare.Api.Tests;

[Collection(ApiCollection.Name)]
public class BookingsTests(ShedShareApiFactory factory)
{
  [Fact]
  public async Task Booking_free_days_creates_a_request()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var (_, item) = await factory.GroupWithItemAsync(aroha, [ben]);
    var start = factory.Today().AddDays(3);

    var response = await ben.RequestBookingAsync(item.Id, start, start.AddDays(2));

    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    var booking = await response.ReadAsync<BookingResponse>();
    Assert.Equal(BookingStatus.Requested, booking.Status);
    Assert.Equal(ben.Id, booking.BorrowerId);
  }

  [Fact]
  public async Task Longer_than_the_item_allows_is_400()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var (_, item) = await factory.GroupWithItemAsync(aroha, [ben], maxDays: 3);
    var start = factory.Today().AddDays(3);

    var response = await ben.RequestBookingAsync(item.Id, start, start.AddDays(4));

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    Assert.Contains("up to 3 days", (await response.ReadAsync<Problem>()).Title);
  }

  [Fact]
  public async Task Booking_your_own_item_is_400()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var (_, item) = await factory.GroupWithItemAsync(aroha, []);
    var start = factory.Today().AddDays(3);

    var response = await aroha.RequestBookingAsync(item.Id, start, start.AddDays(1));

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }

  [Fact]
  public async Task A_return_day_before_the_pick_up_day_is_a_validation_problem()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var (_, item) = await factory.GroupWithItemAsync(aroha, [ben]);
    var start = factory.Today().AddDays(3);

    var response = await ben.RequestBookingAsync(item.Id, start, start.AddDays(-1));

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    var problem = await response.ReadAsync<Problem>();
    Assert.Contains(problem.Errors!.Keys, key => key.Equals("EndDate", StringComparison.OrdinalIgnoreCase));
  }

  [Fact]
  public async Task Overlapping_days_are_409_but_back_to_back_is_fine()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var chloe = await factory.SignUpAsync("chloe");
    var (_, item) = await factory.GroupWithItemAsync(aroha, [ben, chloe]);
    var start = factory.Today().AddDays(3);
    await ben.RequestBookingAsync(item.Id, start, start.AddDays(2));

    var overlap = await chloe.RequestBookingAsync(item.Id, start.AddDays(1), start.AddDays(3));
    var backToBack = await chloe.RequestBookingAsync(item.Id, start.AddDays(2), start.AddDays(3));

    Assert.Equal(HttpStatusCode.Conflict, overlap.StatusCode);
    Assert.Equal(HttpStatusCode.Created, backToBack.StatusCode);
  }
  [Fact]
  public async Task Only_the_owner_can_approve()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var chloe = await factory.SignUpAsync("chloe");
    var (_, item) = await factory.GroupWithItemAsync(aroha, [ben, chloe]);
    var start = factory.Today().AddDays(3);
    var booking = await (await ben.RequestBookingAsync(item.Id, start, start.AddDays(1)))
      .ReadAsync<BookingResponse>();

    var byChloe = await chloe.Client.PostJsonAsync($"/api/bookings/{booking.Id}/approve");
    var byAroha = await aroha.Client.PostJsonAsync($"/api/bookings/{booking.Id}/approve");

    Assert.Equal(HttpStatusCode.Forbidden, byChloe.StatusCode);
    Assert.Equal(BookingStatus.Approved, (await byAroha.ReadAsync<BookingResponse>()).Status);
  }

  [Fact]
  public async Task A_booking_goes_from_request_to_return_with_both_people_confirming()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var (_, item) = await factory.GroupWithItemAsync(aroha, [ben]);
    var today = factory.Today();
    var booking = await (await ben.RequestBookingAsync(item.Id, today, today.AddDays(2)))
      .ReadAsync<BookingResponse>();
    var url = $"/api/bookings/{booking.Id}";

    await aroha.Client.PostJsonAsync($"{url}/approve");

    // One confirmation isn't enough
    await aroha.Client.PostJsonAsync($"{url}/handover", new HandoverRequest(HandoverKind.PickUp, "Scratch on the rail"));
    Assert.Equal(BookingStatus.Approved, (await aroha.Client.GetAsync<BookingResponse>(url)).Status);

    await ben.Client.PostJsonAsync($"{url}/handover", new HandoverRequest(HandoverKind.PickUp, null));
    Assert.Equal(BookingStatus.PickedUp, (await aroha.Client.GetAsync<BookingResponse>(url)).Status);

    await ben.Client.PostJsonAsync($"{url}/handover", new HandoverRequest(HandoverKind.Return, null));
    await aroha.Client.PostJsonAsync($"{url}/handover", new HandoverRequest(HandoverKind.Return, "All good"));

    var returned = await aroha.Client.GetAsync<BookingResponse>(url);
    Assert.Equal(BookingStatus.Returned, returned.Status);
    Assert.NotNull(returned.ReturnedAt);
  }

  [Fact]
  public async Task Two_people_racing_for_the_same_days_cannot_both_win()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var chloe = await factory.SignUpAsync("chloe");
    var (_, item) = await factory.GroupWithItemAsync(aroha, [ben, chloe]);

    // A few rounds, so the requests really do overlap at least once
    for (var round = 0; round < 5; round++)
    {
      var start = factory.Today().AddDays(10 + round * 3);

      var results = await Task.WhenAll(
        ben.RequestBookingAsync(item.Id, start, start.AddDays(2)),
        chloe.RequestBookingAsync(item.Id, start, start.AddDays(2)));

      var codes = results.Select(r => r.StatusCode).Order().ToArray();
      Assert.Equal(new[] { HttpStatusCode.Created, HttpStatusCode.Conflict }, codes);
    }
  }
}
