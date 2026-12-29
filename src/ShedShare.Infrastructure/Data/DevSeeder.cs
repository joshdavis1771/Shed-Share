using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShedShare.Core.Entities;
using ShedShare.Infrastructure.Identity;

namespace ShedShare.Infrastructure.Data;

// Fills an empty development database with one group, 8 members, 25 items
// and a mix of past, current, overdue and upcoming bookings.
public static class DevSeeder
{
  public static readonly string[] Members =
    ["aroha", "ben", "chloe", "dev", "emma", "finn", "grace", "hemi"];

  public const string DemoPassword = "ShedShare-demo1";

  public static async Task SeedAsync(ShedShareDbContext db, UserManager<AppUser> users)
  {
    if (await db.Groups.AnyAsync()) return;

    // Real accounts now. Their ids match the names, so the rest of the seed stays readable.
    foreach (var name in Members)
    {
      var user = new AppUser
      {
        Id = name,
        UserName = $"{name}@shedshare.test",
        Email = $"{name}@shedshare.test",
        EmailConfirmed = true,
        DisplayName = char.ToUpperInvariant(name[0]) + name[1..],
      };

      var result = await users.CreateAsync(user, DemoPassword);
      if (!result.Succeeded)
      {
        throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
      }
    }

    // Group and members
    var group = new Group { Name = "Rata Street", InviteCode = "RATASTRT" };
    for (var i = 0; i < Members.Length; i++)
    {
      group.Memberships.Add(new Membership
      {
        UserId = Members[i],
        Role = i == 0 ? MembershipRole.Admin : MembershipRole.Member,
        TrustedByDefault = i < 3,
      });
    }
    db.Groups.Add(group);
    await db.SaveChangesAsync();

    // Items, spread across the members as owners
    (string Name, string Category, int MaxDays)[] catalogue =
    [
      ("Extension ladder", "Ladders", 3),
      ("Step ladder", "Ladders", 3),
      ("Cordless drill", "Power tools", 2),
      ("Hammer drill", "Power tools", 2),
      ("Circular saw", "Power tools", 2),
      ("Orbital sander", "Power tools", 3),
      ("Hedge trimmer", "Garden", 2),
      ("Lawn mower", "Garden", 1),
      ("Leaf blower", "Garden", 2),
      ("Wheelbarrow", "Garden", 3),
      ("Pruning saw", "Garden", 3),
      ("Water blaster", "Cleaning", 1),
      ("Carpet cleaner", "Cleaning", 2),
      ("Box trailer", "Vehicles", 2),
      ("Bike rack", "Vehicles", 7),
      ("4-person tent", "Camping", 7),
      ("Camp stove", "Camping", 7),
      ("Chilly bin", "Camping", 7),
      ("Sleeping mats (x2)", "Camping", 7),
      ("Kayak", "Outdoors", 3),
      ("Stand-up paddleboard", "Outdoors", 3),
      ("Folding tables (x4)", "Party", 3),
      ("Gazebo", "Party", 3),
      ("Sewing machine", "Hobbies", 7),
      ("Projector and screen", "Party", 2),
    ];

    var items = catalogue.Select((c, i) => new Item
    {
      GroupId = group.Id,
      OwnerId = Members[i % Members.Length],
      Name = c.Name,
      Category = c.Category,
      MaxDays = c.MaxDays,
      AutoApprove = i % 4 == 0,
    }).ToList();
    db.Items.AddRange(items);
    await db.SaveChangesAsync();

    // Bookings
    var today = DateOnly.FromDateTime(DateTime.Today);

    // borrowerOffset is 1-7, so the borrower is never the item's owner
    Booking MakeBooking(int item, int borrowerOffset, int startInDays, int days,
      BookingStatus status, int returnedDaysLate = 0)
    {
      var start = today.AddDays(startInDays);
      var end = start.AddDays(days);
      return new Booking
      {
        ItemId = items[item].Id,
        BorrowerId = Members[(item + borrowerOffset) % Members.Length],
        StartDate = start,
        EndDate = end,
        Status = status,
        ReturnedAt = status == BookingStatus.Returned
          ? new DateTimeOffset(end.AddDays(returnedDaysLate).ToDateTime(new TimeOnly(17, 0)))
          : null,
      };
    }

    db.Bookings.AddRange(
    [
      // Returned on time
      MakeBooking(0, 1, -30, 2, BookingStatus.Returned),
      MakeBooking(2, 2, -25, 2, BookingStatus.Returned),
      MakeBooking(15, 3, -40, 5, BookingStatus.Returned),
      MakeBooking(7, 4, -14, 1, BookingStatus.Returned),

      // Returned late (these count against the borrower's record)
      MakeBooking(13, 1, -21, 2, BookingStatus.Returned, returnedDaysLate: 2),
      MakeBooking(11, 5, -10, 1, BookingStatus.Returned, returnedDaysLate: 1),

      // Out right now
      MakeBooking(3, 2, -1, 2, BookingStatus.PickedUp),
      MakeBooking(19, 3, 0, 3, BookingStatus.PickedUp),

      // Past the return day
      MakeBooking(6, 4, -6, 2, BookingStatus.Overdue),
      MakeBooking(21, 6, -4, 2, BookingStatus.PickedUp), // the Stage 4 job should flag this one

      // Coming up
      MakeBooking(0, 3, 5, 2, BookingStatus.Approved),
      MakeBooking(15, 2, 12, 4, BookingStatus.Approved),
      MakeBooking(1, 5, 3, 1, BookingStatus.Requested),
      MakeBooking(13, 6, 9, 2, BookingStatus.Requested),

      // Didn't happen
      MakeBooking(8, 1, -8, 1, BookingStatus.Cancelled),
      MakeBooking(20, 7, 2, 2, BookingStatus.Declined),
    ]);
    await db.SaveChangesAsync();
  }
}
