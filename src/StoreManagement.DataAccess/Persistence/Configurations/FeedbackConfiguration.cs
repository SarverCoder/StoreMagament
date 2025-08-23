using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreManagement.Domain.Entities;

namespace StoreManagement.DataAccess.Persistence.Configurations;

public class FeedbackConfiguration : IEntityTypeConfiguration<Feedback>
{
    public void Configure(EntityTypeBuilder<Feedback> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(o => o.Employee)
            .WithMany(x => x.Feedbacks)
            .HasForeignKey(fk => fk.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}