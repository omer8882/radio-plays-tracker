using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RadioPlaysTracker.Core.Models;

namespace RadioPlaysTracker.Infrastructure.Data.Configurations;

public class UsageCountConfiguration : IEntityTypeConfiguration<UsageCount>
{
    public void Configure(EntityTypeBuilder<UsageCount> builder)
    {
        builder.ToTable("usage_daily");

        builder.HasKey(u => new { u.Day, u.Event, u.Label });

        builder.Property(u => u.Day).HasColumnName("day");
        builder.Property(u => u.Event).HasColumnName("event").HasMaxLength(40);
        builder.Property(u => u.Label).HasColumnName("label").HasMaxLength(40);
        builder.Property(u => u.Count).HasColumnName("count");
    }
}
