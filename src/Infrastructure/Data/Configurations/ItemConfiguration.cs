using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("Item");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.Quantity)
            .IsRequired();

        builder.HasOne(e => e.Product)
            .WithMany(p => p.Items)
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Cascade); // Cascade delete on product delete
    }
}
