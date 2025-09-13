using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreManagement.Domain.Entities;

namespace StoreManagement.DataAccess.Persistence.Configurations;

public class DebtConfiguration : IEntityTypeConfiguration<Debt>
{
    public void Configure(EntityTypeBuilder<Debt> builder)
    {
        // Order bilan bog‘lash
        builder.HasOne(d => d.Order)
            .WithMany(o => o.Debts)   // agar Order ichida ICollection<Debt> bo‘lsa
            .HasForeignKey(d => d.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // Product bilan bog‘lash
        builder.HasOne(d => d.Product)
            .WithMany(p => p.Debts)   // agar Product ichida ICollection<Debt> bo‘lsa
            .HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.DebtAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(d => d.PaidAmount)
            .HasColumnType("decimal(18,2)");
    }
}