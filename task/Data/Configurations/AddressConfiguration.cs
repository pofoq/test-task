using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using task.Entities;

namespace task.Data.Configurations;

public sealed class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("addresses");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.OfficeId)
            .IsUnique()
            .HasDatabaseName("IX_addresses_offcie_id");

        builder.Property(x => x.OfficeId)
            .IsRequired();
    }
}
