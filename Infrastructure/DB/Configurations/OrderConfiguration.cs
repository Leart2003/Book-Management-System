using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.DB.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(o => o.Status).HasMaxLength(32).IsRequired();
        builder.Property(o => o.TotalPrice).HasPrecision(18, 2);
        builder.HasIndex(o => new { o.UserId, o.OrderDate });
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Orders_Status_Valid", "[Status] IN ('Pending', 'Completed', 'Cancelled')");
            t.HasCheckConstraint("CK_Orders_TotalPrice_NonNegative", "[TotalPrice] >= 0");
        });
    }
}
