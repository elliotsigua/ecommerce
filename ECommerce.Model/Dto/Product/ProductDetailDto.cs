namespace ECommerce.Model.Dto;

public class ProductDetailDto : ProductDto
{
    public string? Description { get; set; }
    public int Stock { get; set; }
}
