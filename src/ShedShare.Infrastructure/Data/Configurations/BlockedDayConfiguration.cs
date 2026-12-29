using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShedShare.Core.Entities;

namespace ShedShare.Infrastructure.Data.Configurations;

public class BlockedDayConfiguration : IEntityTypeConfiguration<BlockedDay>
{
  public void Configure(EntityTypeBuilder<BlockedDay> builder)
  {
    builder.HasKey(b => new { b.ItemId, b.Day });

    builder.HasOne<Item>()
      .WithMany()
      .HasForeignKey(b => b.ItemId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
