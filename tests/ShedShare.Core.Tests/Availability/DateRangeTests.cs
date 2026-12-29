using ShedShare.Core.Availability;

namespace ShedShare.Core.Tests.Availability;
public class DateRangeTests
{
  // Days in January 2027, to keep the cases readable
  private static DateRange Jan(int start, int end) =>
    new(new DateOnly(2027, 1, start), new DateOnly(2027, 1, end));

  [Theory]
  [InlineData(5, 8, 6, 7)]   // b sits inside a
  [InlineData(5, 8, 4, 9)]   // a sits inside b
  [InlineData(5, 8, 7, 10)]  // b starts before a ends
  [InlineData(5, 8, 3, 6)]   // b ends after a starts
  [InlineData(5, 8, 5, 8)]   // the same days
  [InlineData(5, 6, 5, 6)]   // one day each, same day
  public void Overlapping_ranges_overlap(int aStart, int aEnd, int bStart, int bEnd)
  {
    var a = Jan(aStart, aEnd);
    var b = Jan(bStart, bEnd);

    Assert.True(a.Overlaps(b));
    Assert.True(b.Overlaps(a));
  }

  [Theory]
  [InlineData(5, 8, 8, 10)]  // b picks up on a's return day
  [InlineData(5, 8, 2, 5)]   // b returns on a's pick-up day
  [InlineData(5, 8, 10, 12)] // a gap between them
  public void Separate_ranges_do_not_overlap(int aStart, int aEnd, int bStart, int bEnd)
  {
    var a = Jan(aStart, aEnd);
    var b = Jan(bStart, bEnd);

    Assert.False(a.Overlaps(b));
    Assert.False(b.Overlaps(a));
  }

  [Fact]
  public void Days_counts_from_pick_up_to_return()
  {
    Assert.Equal(3, Jan(5, 8).Days);
  }

  [Fact]
  public void End_must_be_after_start()
  {
    Assert.Throws<ArgumentException>(() => Jan(5, 5));
    Assert.Throws<ArgumentException>(() => Jan(6, 5));
  }

  [Fact]
  public void Contains_includes_the_pick_up_day_but_not_the_return_day()
  {
    var range = Jan(5, 8);

    Assert.True(range.Contains(new DateOnly(2027, 1, 5)));
    Assert.True(range.Contains(new DateOnly(2027, 1, 7)));
    Assert.False(range.Contains(new DateOnly(2027, 1, 8)));
    Assert.False(range.Contains(new DateOnly(2027, 1, 4)));
  }
}
