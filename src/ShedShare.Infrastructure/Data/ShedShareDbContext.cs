using Microsoft.EntityFrameworkCore;
using ShedShare.Core.Entities;
namespace ShedShare.Infrastructure.Data;

public class ShedShareDbContext(DbContextOptions<ShedShareDbContext> options) : DbContext(options)
{
  public DbSet<Group> Groups => Set<Group>();
  public DbSet<Membership> Memberships => Set<Membership>();
  public DbSet<Item> Items => Set<Item>();
  public DbSet<Booking> Bookings => Set<Booking>();
  public DbSet<BlockedDay> BlockedDays => Set<BlockedDay>();
  public DbSet<Handover> Handovers => Set<Handover>();
  public DbSet<WaitlistEntry> WaitlistEntries => Set<WaitlistEntry>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShedShareDbContext).Assembly);
  }
}
