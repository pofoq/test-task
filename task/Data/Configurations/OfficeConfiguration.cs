using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using task.Entities;

namespace task.Data.Configurations;

public sealed class OfficeConfiguration : IEntityTypeConfiguration<Office>
{
    public void Configure(EntityTypeBuilder<Office> builder)
    {
        builder.ToTable("offices");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.Code)
            .HasDatabaseName("IX_offices_code")
            .HasFilter("\"Code\" IS NOT NULL");

        builder.Property(x => x.Uuid)
            .HasMaxLength(36);

        builder.Property(x => x.WorkTime)
            .IsRequired(false);

        builder.Property(x => x.CountryCode)
            .HasMaxLength(2)
            .IsRequired()
            .HasDefaultValue("ru");

        builder.HasOne(x => x.Address)
            .WithOne(x => x.Office)
            .HasForeignKey<Address>(x => x.OfficeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Coordinates)
            .WithOne(x => x.Office)
            .HasForeignKey<Coordinates>(x => x.OfficeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Phones)
            .WithOne(x => x.Office)
            .HasForeignKey(x => x.OfficeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
