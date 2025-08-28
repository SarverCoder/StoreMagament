using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreManagement.Domain.Entities;

namespace StoreManagement.DataAccess.Persistence.Configurations;

public class StoreTariffConfiguration : IEntityTypeConfiguration<StoreTariff>
{
    public void Configure(EntityTypeBuilder<StoreTariff> builder)
    {

        builder.HasKey(x => x.Id);

        // Store bilan aloqasi
        builder.HasOne(x => x.Store)
            .WithMany(s => s.StoreTariffs)
            .HasForeignKey(x => x.StoreId)
            .OnDelete(DeleteBehavior.Cascade);

        // Tariff bilan aloqasi
        builder.HasOne(x => x.Tariff)
            .WithMany(x => x.StoreTariffs)
            .HasForeignKey(x => x.TariffId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}