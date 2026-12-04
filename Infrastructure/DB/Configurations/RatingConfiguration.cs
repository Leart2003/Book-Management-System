using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.DB.Configurations;

public sealed class RatingConfiguration : IEntityTypeConfiguration<Rating>
{
    public void Configure(EntityTypeBuilder<Rating> builder)
    {
        builder.HasIndex(r => new { r.UserId, r.BookId }).IsUnique().HasFilter("[UserId] IS NOT NULL");
        builder.ToTable(t => t.HasCheckConstraint("CK_Rating_Stars_Range", "[Stars] >= 1 AND [Stars] <= 5"));
    }
}
