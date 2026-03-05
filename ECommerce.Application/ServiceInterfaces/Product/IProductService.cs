using ECommerce.Model.Dto;
using ECommerce.Model.Pagination;

namespace ECommerce.Application.ServiceInterfaces;

public interface IProductService
{
    Task<ProductDetailDto> GetByIdAsync(long entityId);
    Task<PagedResult<ProductDto>> SearchAsync(ProductSearchDto search);
    Task<List<long>> AddAsync(params ProductCreateDto[] payloads);
    Task<ProductDto> UpdateAsync(long entityId, ProductUpdateDto payload);
    Task<long[]> DeleteAsync(params long[] entityIds);
}
