using ECommerce.Model.Pagination;

namespace ECommerce.Model.Dto;

public class ProductSearchDto
{
    public long? ProductCategoryId { get; set; }
    public string? Name { get; set; }

    public PaginationParams PaginationParams { get; set; } = new PaginationParams();
}
