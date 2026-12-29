using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShedShare.Core.Entities;
using ShedShare.Infrastructure.Identity;
namespace ShedShare.Infrastructure.Data.Configurations;

public class ItemConfiguration : IEntityTypeConfiguration<Item>
{
  public void Configure(EntityTypeBuilder<Item>builder)
  {
    builder.Property(i => i.Name).HasMaxLength(100);
    builder.Property(i => i.Category).HasMaxLength(50);
    builder.Property(i => i.Notes).HasMaxLength(2000);
    builder.Property(i => i.OwnerId).HasMaxLength(450);

    builder.HasOne<Group>()
        .WithMany()
        .HasForeignKey(i => i.GroupId)
        .OnDelete(DeleteBehavior.Cascade);

      builder.HasIndex(i => new { i.GroupId, i.Category });

    builder.HasOne<AppUser>().WithMany().HasForeignKey(i => i.OwnerId).OnDelete(DeleteBehavior.Restrict);
  }
}
