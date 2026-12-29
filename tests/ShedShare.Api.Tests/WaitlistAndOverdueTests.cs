using System.Net;
using ShedShare.Api.Contracts;
using ShedShare.Core.Entities;
using ShedShare.Core.Records;

namespace ShedShare.Api.Tests;

[Collection(ApiCollection.Name)]
public class WaitlistAndOverdueTests(ShedShareApiFactory factory)
{
  [Fact]
  public async Task Cancelling_offers_the_days_to_the_first_person_waiting()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var chloe = await factory.SignUpAsync("chloe");
    var (_, item) = await factory.GroupWithItemAsync(aroha, [ben, chloe]);
    var start = factory.Today().AddDays(5);
    var bensBooking = await (await ben.RequestBookingAsync(item.Id, start, start.AddDays(2)))
      .ReadAsync<BookingResponse>();

    var join = await chloe.Client.PostJsonAsync(
      $"/api/items/{item.Id}/waitlist", new JoinWaitlistRequest(start, start.AddDays(2)));
    Assert.Equal(HttpStatusCode.Created, join.StatusCode);

    await ben.Client.PostJsonAsync($"/api/bookings/{bensBooking.Id}/cancel");

    var queue = await chloe.Client.GetAsync<List<WaitlistEntryResponse>>($"/api/items/{item.Id}/waitlist");
    Assert.True(Assert.Single(queue).HasLiveOffer);

    var claim = await chloe.Client.PostJsonAsync($"/api/items/{item.Id}/waitlist/claim");
    Assert.Equal(HttpStatusCode.Created, claim.StatusCode);
  }

  [Fact]
  public async Task Joining_the_queue_for_free_days_is_refused()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var (_, item) = await factory.GroupWithItemAsync(aroha, [ben]);
    var start = factory.Today().AddDays(5);

    var join = await ben.Client.PostJsonAsync(
      $"/api/items/{item.Id}/waitlist", new JoinWaitlistRequest(start, start.AddDays(2)));

    Assert.Equal(HttpStatusCode.BadRequest, join.StatusCode);
  }

  [Fact]
  public async Task An_offer_that_runs_out_passes_to_the_next_person()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var chloe = await factory.SignUpAsync("chloe");
    var dev = await factory.SignUpAsync("dev");
    var (_, item) = await factory.GroupWithItemAsync(aroha, [ben, chloe, dev]);
    var start = factory.Today().AddDays(5);
    var bensBooking = await (await ben.RequestBookingAsync(item.Id, start, start.AddDays(2)))
      .ReadAsync<BookingResponse>();
    await chloe.Client.PostJsonAsync($"/api/items/{item.Id}/waitlist", new JoinWaitlistRequest(start, start.AddDays(2)));
    await dev.Client.PostJsonAsync($"/api/items/{item.Id}/waitlist", new JoinWaitlistRequest(start, start.AddDays(2)));

    await ben.Client.PostJsonAsync($"/api/bookings/{bensBooking.Id}/cancel");

    var queue = await dev.Client.GetAsync<List<WaitlistEntryResponse>>($"/api/items/{item.Id}/waitlist");
    Assert.True(queue.Single(e => e.UserId == chloe.Id).HasLiveOffer);
    Assert.False(queue.Single(e => e.UserId == dev.Id).HasLiveOffer);

    // Chloe doesn't answer for a day
    factory.Clock.Advance(TimeSpan.FromHours(25));
    await factory.RunSweepAsync();

    queue = await dev.Client.GetAsync<List<WaitlistEntryResponse>>($"/api/items/{item.Id}/waitlist");
    var next = Assert.Single(queue);
    Assert.Equal(dev.Id, next.UserId);
    Assert.True(next.HasLiveOffer);
  }

  [Fact]
  public async Task An_item_kept_past_its_return_day_is_marked_overdue()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var (_, item) = await factory.GroupWithItemAsync(aroha, [ben]);
    var today = factory.Today();
    var booking = await (await ben.RequestBookingAsync(item.Id, today, today.AddDays(1)))
      .ReadAsync<BookingResponse>();
    var url = $"/api/bookings/{booking.Id}";
    await aroha.Client.PostJsonAsync($"{url}/approve");
    await aroha.Client.PostJsonAsync($"{url}/handover", new HandoverRequest(HandoverKind.PickUp, null));
    await ben.Client.PostJsonAsync($"{url}/handover", new HandoverRequest(HandoverKind.PickUp, null));

    factory.Clock.Advance(TimeSpan.FromDays(2));
    await factory.RunSweepAsync();

    Assert.Equal(BookingStatus.Overdue, (await ben.Client.GetAsync<BookingResponse>(url)).Status);

    var record = await aroha.Client.GetAsync<LendingRecord>($"/api/members/{ben.Id}/record");
    Assert.Equal(1, record.CurrentlyOverdue);
  }
}
