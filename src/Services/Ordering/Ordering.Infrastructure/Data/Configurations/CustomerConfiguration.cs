using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Domain.Models;
using Ordering.Domain.ValueObjects;

namespace Ordering.Infrastructure.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        // 1. Primary Key Configuration
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasConversion(
                customerId => customerId.Value,
                dbId => CustomerId.Of(dbId));

        // 2. UNIQUE INDEX ON ID (The Fix for Duplicate CustomerId)
        // This prevents the same GUID from being registered twice in the Customers table
        builder.HasIndex(c => c.Id).IsUnique();

        // 3. Name Configuration
        builder.Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();

        // 4. Email Configuration
        builder.Property(c => c.Email)
            .HasMaxLength(255);

        builder.HasIndex(c => c.Email)
            .IsUnique();
    }
}