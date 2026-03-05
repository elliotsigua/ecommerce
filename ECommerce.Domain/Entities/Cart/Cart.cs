namespace ECommerce.Domain.Entities;

public class Cart : BaseEntity
{
    public long UserId { get; set; }

    public virtual User User { get; set; } = null!;
    public virtual ICollection<ProductCart>? ProductCarts { get; set; } = [];
}
