using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShedShare.Core.Entities;
using ShedShare.Infrastructure.Identity;

namespace ShedShare.Infrastructure.Data.Configurations;

public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
  public void Configure(EntityTypeBuilder<Membership> builder)
  {
    // A person can only be in a group once
    builder.HasKey(m => new { m.GroupId, m.UserId });
    builder.Property(m => m.UserId).HasMaxLength(450);
    builder.Property(m => m.Role).HasConversion<string>().HasMaxLength(20);
    builder.HasIndex(m => m.UserId); // "which groups am I in?"

    builder.HasOne<AppUser>().WithMany().HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
  }
}
