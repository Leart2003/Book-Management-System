using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.DB.Configurations;

public sealed class KommentConfiguration : IEntityTypeConfiguration<Komment>
{
    public void Configure(EntityTypeBuilder<Komment> builder) => builder.Property(c => c.Content).HasMaxLength(4000).IsRequired();
}
