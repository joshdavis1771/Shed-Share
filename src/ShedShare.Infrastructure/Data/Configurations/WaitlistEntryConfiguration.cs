using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShedShare.Core.Entities;
using ShedShare.Infrastructure.Identity;

namespace ShedShare.Infrastructure.Data.Configurations;

public class WaitlistEntryConfiguration : IEntityTypeConfiguration<WaitlistEntry>
{
  public void Configure(EntityTypeBuilder<WaitlistEntry> builder)
  {
    builder.Property(e => e.UserId).HasMaxLength(450);
    builder.Ignore(e => e.Dates);
    builder.Ignore(e => e.HasOffer);

    // One place in the queue per person per item
    builder.HasIndex(e => new { e.ItemId, e.UserId }).IsUnique();
    builder.HasIndex(e => new { e.ItemId, e.Position });
    builder.HasIndex(e => e.OfferExpiresAt); // the sweep looks these up

    builder.HasOne<Item>()
      .WithMany()
      .HasForeignKey(e => e.ItemId)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasOne<AppUser>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
  }
}
