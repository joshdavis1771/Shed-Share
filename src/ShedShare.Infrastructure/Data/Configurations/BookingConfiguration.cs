using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShedShare.Core.Entities;
using ShedShare.Infrastructure.Identity;
namespace ShedShare.Infrastructure.Data.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
  public void Configure(EntityTypeBuilder<Booking>builder)
  {
    builder.Property(b => b.BorrowerId).HasMaxLength(450);
    builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
    builder.HasOne<Item>()
        .WithMany()
        .HasForeignKey(b => b.ItemId)
        .OnDelete(DeleteBehavior.Cascade);

      builder.HasIndex(b => new { b.ItemId, b.StartDate, b.EndDate });

    builder.HasOne<AppUser>().WithMany().HasForeignKey(b => b.BorrowerId).OnDelete(DeleteBehavior.Restrict);
  }
}
