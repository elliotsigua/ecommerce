using ECommerce.Model.Pagination;

namespace ECommerce.Model.Dto;

public class ProductCategorySearchDto
{
    public string? Name { get; set; }

    public PaginationParams PaginationParams { get; set; } = new PaginationParams();
}
