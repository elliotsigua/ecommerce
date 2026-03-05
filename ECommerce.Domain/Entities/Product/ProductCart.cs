namespace ECommerce.Domain.Entities;

public class ProductCart : BaseEntity
{
    public long CartId { get; set; }
    public long ProductId { get; set; }
    public int Quantity { get; set; }

    public virtual Product Product { get; set; } = null!;
    public virtual Cart Cart { get; set; } = null!;
}
