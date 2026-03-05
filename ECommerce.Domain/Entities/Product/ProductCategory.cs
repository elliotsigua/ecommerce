namespace ECommerce.Domain.Entities;

public class ProductCategory : BaseEntity
{
    public string? Name { get; set; }
    public string? Description { get; set; }

    public virtual ICollection<ProductProductCategory>? Products { get; set; } = [];
}
