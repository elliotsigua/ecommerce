namespace ECommerce.Model.Dto;

public class ProductUpdateDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? ShortDescription { get; set; }
    public string? ImageUrl { get; set; }
    public decimal? Price { get; set; }
    public int? Stock { get; set; }
}
