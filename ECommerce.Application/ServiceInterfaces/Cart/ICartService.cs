using ECommerce.Model.Dto;
using ECommerce.Model.Pagination;

namespace ECommerce.Application.ServiceInterfaces;

public interface ICartService
{
    Task<long> AddAsync(CartCreateDto payload);

    Task<PagedResult<ProductDto>> SearchProductsAsync(long cartId, ProductSearchDto search);
    Task AddProductToCartAsync(long cartId, long productId);
    Task UpdateProductQuantityFromCartAsync(long cartId, long productId, int quantity);
    Task DeleteProductFromCartAsync(long cartId, long productId);
}
