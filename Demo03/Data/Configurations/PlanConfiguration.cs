using Demo03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo03.Data.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.ToTable("Plans");

        builder.HasKey(plan => plan.Id);

        builder.Property(plan => plan.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(plan => plan.Description)
            .HasMaxLength(500);

        builder.Property(plan => plan.Price)
            .HasPrecision(18, 2);

        builder.Property(plan => plan.IsActive)
            .HasDefaultValue(true);
    }
}
