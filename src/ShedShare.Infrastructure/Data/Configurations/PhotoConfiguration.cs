using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShedShare.Core.Entities;

namespace ShedShare.Infrastructure.Data.Configurations;

public class PhotoConfiguration : IEntityTypeConfiguration<Photo>
{
  public void Configure(EntityTypeBuilder<Photo> builder)
  {
    builder.Property(p => p.BlobPath).HasMaxLength(300);

    builder.HasOne<Item>()
      .WithMany()
      .HasForeignKey(p => p.ItemId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
