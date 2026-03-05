using ECommerce.Model.Dto;
using ECommerce.Model.Pagination;

namespace ECommerce.Application.ServiceInterfaces;

public interface IProductCategoryService
{
    Task<ProductCategoryDto> GetByIdAsync(long entityId);
    Task<PagedResult<ProductCategoryDto>> SearchAsync(ProductCategorySearchDto search);
    Task<List<long>> AddAsync(params ProductCategoryCreateDto[] payloads);
    Task<ProductCategoryDto> UpdateAsync(long entityId, ProductCategoryUpdateDto payload);
    Task<long[]> DeleteAsync(params long[] entityIds);
}
