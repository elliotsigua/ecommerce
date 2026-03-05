using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Domain.Mappings;

public class ProductCartMap : ECommerceTypeConfiguration<ProductCart>
{
    public override void Configure(EntityTypeBuilder<ProductCart> builder)
    {
        builder.ToTable("ProductCarts");

        builder.Property(pc => pc.Quantity)
               .IsRequired();

        builder.HasOne(pc => pc.Cart)
               .WithMany(c => c.ProductCarts)
               .HasForeignKey(pc => pc.CartId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
