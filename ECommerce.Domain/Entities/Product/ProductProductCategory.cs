namespace ECommerce.Domain.Entities;

public class ProductProductCategory : BaseEntity
{
    public long ProductId { get; set; }
    public long ProductCategoryId { get; set; }

    public virtual Product Product { get; set; } = null!;
    public virtual ProductCategory ProductCategory { get; set; } = null!;
}
