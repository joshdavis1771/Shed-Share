using Microsoft.Extensions.Time.Testing;
using ShedShare.Core.Availability;
using ShedShare.Core.Entities;
using ShedShare.Core.Waitlist;

namespace ShedShare.Core.Tests.Waitlist;

public class WaitlistRulesTests
{
  private static readonly DateOnly Today = new(2027, 1, 1);
  private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2027, 1, 1, 9, 0, 0, TimeSpan.Zero));

  private static DateOnly Jan(int day) => new(2027, 1, day);

  private static Item Ladder() => new()
  {
    Id = 1, OwnerId = "aroha", Name = "Ladder", Category = "Ladders", MaxDays = 7,
  };

  private static WaitlistEntry Entry(int id, string user, int start, int end, int position) => new()
  {
    Id = id, ItemId = 1, UserId = user, StartDate = Jan(start), EndDate = Jan(end), Position = position,
  };

  private IReadOnlyList<WaitlistEntry> Pick(WaitlistEntry[] entries, DateRange[]? booked = null) =>
    WaitlistRules.PickNewOffers(Ladder(), entries, booked ?? [], [], Today, _clock.GetUtcNow());

  [Fact]
  public void The_first_person_whose_days_now_fit_gets_the_offer()
  {
    var ben = Entry(1, "ben", 5, 8, position: 1);     // still clashes with a booking
    var chloe = Entry(2, "chloe", 10, 12, position: 2); // free now

    var offers = Pick([ben, chloe], booked: [new DateRange(Jan(6), Jan(9))]);

    Assert.Same(chloe, Assert.Single(offers));
  }

  [Fact]
  public void When_two_people_want_the_same_days_the_earlier_place_wins()
  {
    var ben = Entry(1, "ben", 5, 8, position: 1);
    var chloe = Entry(2, "chloe", 5, 8, position: 2);

    // The list order doesn't matter, the position does
    var offers = Pick([chloe, ben]);

    Assert.Same(ben, Assert.Single(offers));
  }

  [Fact]
  public void People_who_want_different_days_can_all_get_offers()
  {
    var ben = Entry(1, "ben", 5, 8, position: 1);
    var chloe = Entry(2, "chloe", 8, 10, position: 2); // picks up on ben's return day

    Assert.Equal(2, Pick([ben, chloe]).Count);
  }

  [Fact]
  public void An_offer_lasts_24_hours()
  {
    var ben = Entry(1, "ben", 5, 8, position: 1);
    ben.MakeOffer(_clock.GetUtcNow());

    _clock.Advance(TimeSpan.FromHours(23));
    Assert.True(ben.OfferIsActive(_clock.GetUtcNow()));

    _clock.Advance(TimeSpan.FromHours(1));
    Assert.False(ben.OfferIsActive(_clock.GetUtcNow()));
  }

  [Fact]
  public void A_live_offer_holds_its_days_against_the_next_person()
  {
    var ben = Entry(1, "ben", 5, 8, position: 1);
    ben.MakeOffer(_clock.GetUtcNow());
    var chloe = Entry(2, "chloe", 6, 9, position: 2);

    Assert.Empty(Pick([ben, chloe]));
  }

  [Fact]
  public void Once_an_offer_runs_out_it_passes_to_the_next_person()
  {
    var ben = Entry(1, "ben", 5, 8, position: 1);
    ben.MakeOffer(_clock.GetUtcNow());
    var chloe = Entry(2, "chloe", 6, 9, position: 2);

    _clock.Advance(TimeSpan.FromHours(25));

    Assert.Same(chloe, Assert.Single(Pick([ben, chloe])));
  }

  [Fact]
  public void Nobody_is_offered_days_that_are_still_booked()
  {
    var ben = Entry(1, "ben", 5, 8, position: 1);

    Assert.Empty(Pick([ben], booked: [new DateRange(Jan(4), Jan(6))]));
  }
}
