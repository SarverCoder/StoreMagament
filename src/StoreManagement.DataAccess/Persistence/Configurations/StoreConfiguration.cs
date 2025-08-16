using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreManagement.Domain.Entities;

namespace StoreManagement.DataAccess.Persistence.Configurations;

public class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        builder.HasIndex(x => x.PhoneNumber)
          .IsUnique();
        builder.HasMany(s => s.InventoryItems)
            .WithOne(i => i.Store)
            .HasForeignKey(i => i.StoreId);
    }
}