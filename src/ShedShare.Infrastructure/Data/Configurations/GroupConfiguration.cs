using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShedShare.Core.Entities;
using ShedShare.Core.Services;

namespace ShedShare.Infrastructure.Data.Configurations;

public class GroupConfiguration : IEntityTypeConfiguration<Group>
{
  public void Configure(EntityTypeBuilder<Group> builder)
  {
    builder.Property(g => g.Name).HasMaxLength(100);
    builder.Property(g => g.InviteCode).HasMaxLength(InviteCode.Length);
    builder.HasIndex(g => g.InviteCode).IsUnique();

    builder.HasMany(g => g.Memberships)
        .WithOne()
        .HasForeignKey(m => m.GroupId)
        .OnDelete(DeleteBehavior.Cascade);
  }
}
