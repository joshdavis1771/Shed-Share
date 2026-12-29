namespace ShedShare.Core.Availability;

// A booking's days: from the pick-up day up to, but not including, the return day.
// That way a morning return and an afternoon pick-up on the same day don't clash.
public readonly record struct DateRange
{
  public DateOnly Start { get; }
  public DateOnly End { get; }

  public DateRange(DateOnly start, DateOnly end)
  {
    if (end <= start)
    {
      throw new ArgumentException("The end must be after the start.", nameof(end));
    }

    Start = start;
    End = end;
  }

  public int Days => End.DayNumber - Start.DayNumber;

  // Two ranges overlap when each one starts before the other ends
  public bool Overlaps(DateRange other) => Start < other.End && other.Start < End;

  public bool Contains(DateOnly day) => day >= Start && day < End;
}
