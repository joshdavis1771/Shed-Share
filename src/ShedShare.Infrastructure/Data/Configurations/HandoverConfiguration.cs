using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShedShare.Core.Entities;

namespace ShedShare.Infrastructure.Data.Configurations;

public class HandoverConfiguration : IEntityTypeConfiguration<Handover>
{
  public void Configure(EntityTypeBuilder<Handover> builder)
  {
    builder.Property(h => h.Kind).HasConversion<string>().HasMaxLength(20);
    builder.Property(h => h.Note).HasMaxLength(2000);
    builder.Property(h => h.PhotoBlobPath).HasMaxLength(300);
    builder.Ignore(h => h.IsComplete);

    // One pick-up and one return per booking
    builder.HasIndex(h => new { h.BookingId, h.Kind }).IsUnique();

    builder.HasOne<Booking>()
      .WithMany()
      .HasForeignKey(h => h.BookingId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
