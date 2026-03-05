namespace ECommerce.Model.Dto;

public class ProductCartDto
{
    public long CartId { get; set; }
    public long ProductId { get; set; }
    public int Quantity { get; set; }

    public ProductDto? Product { get; set; }
}
