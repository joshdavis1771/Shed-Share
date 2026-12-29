using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShedShare.Core.Entities;
using ShedShare.Infrastructure.Identity;

namespace ShedShare.Infrastructure.Data;

// IdentityDbContext adds the AspNetUsers, AspNetRoles... tables to the same database
public class ShedShareDbContext(DbContextOptions<ShedShareDbContext> options)
  : IdentityDbContext<AppUser>(options)
{
  public DbSet<Group> Groups => Set<Group>();
  public DbSet<Membership> Memberships => Set<Membership>();
  public DbSet<Item> Items => Set<Item>();
  public DbSet<BlockedDay> BlockedDays => Set<BlockedDay>();
  public DbSet<Photo> Photos => Set<Photo>();
  public DbSet<Booking> Bookings => Set<Booking>();
  public DbSet<Handover> Handovers => Set<Handover>();
  public DbSet<WaitlistEntry> WaitlistEntries => Set<WaitlistEntry>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder); // Identity's tables: must come first
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShedShareDbContext).Assembly);
  }
}
