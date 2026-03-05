using AutoMapper;
using ECommerce.Application.ServiceInterfaces;
using ECommerce.Core.Extensions;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Repositories;
using ECommerce.Model.Dto;
using ECommerce.Model.Pagination;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Services;

public class CartService(
    IRepository<Cart> cartRepository,
    IRepository<Product> productRepository,
    IRepository<ProductCart> productCartRepository,
    IMapper mapper,
    ILogger<CartService> logger) : ICartService
{
    private readonly IRepository<Cart> _cartRepository = cartRepository;
    private readonly IRepository<Product> _productRepository = productRepository;
    private readonly IRepository<ProductCart> _productCartRepository = productCartRepository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<CartService> _logger = logger;

    public async Task<long> AddAsync(CartCreateDto payload)
    {
        var entities = _mapper.Map<Cart[]>(payload);
        var entityIds = await _cartRepository.AddAsync(entities);

        return entityIds.FirstOrDefault();
    }

    public async Task AddProductToCartAsync(long cartId, long productId)
    {
        var cartExists = await _cartRepository
            .TableNoTracking
            .AnyAsync(c => c.Id == cartId);
        if (!cartExists) throw new Exception("Cart not found");

        var productExists = await _productRepository
            .TableNoTracking
            .AnyAsync(p => p.Id == productId);
        if (!productExists) throw new Exception("Product not found");

        var existing = await _productCartRepository.Table
            .FirstOrDefaultAsync(pc => pc.CartId == cartId && pc.ProductId == productId);

        if (existing != null)
        {
            existing.Quantity += 1;
        }
        else
        {
            await _productCartRepository.AddAsync(new ProductCart
            {
                CartId = cartId,
                ProductId = productId,
                Quantity = 1
            });
        }
    }

    public async Task DeleteProductFromCartAsync(long cartId, long productId)
    {
        var entity = await _productCartRepository
            .Table
            .FirstOrDefaultAsync(pc =>
                pc.CartId == cartId &&
                pc.ProductId == productId);
        if (entity == null) return;

        await _productCartRepository.DeleteAsync(entity.Id);
    }

    public async Task<PagedResult<ProductDto>> SearchProductsAsync(long cartId, ProductSearchDto search)
    {
        var query = _productCartRepository
            .TableNoTracking
            .Where(pc => pc.CartId == cartId)
            .Select(pc => pc.Product!);

        var result = await query
            .WhereIf(!string.IsNullOrWhiteSpace(search.Name),p => p.Name!.Contains(search.Name!))
            .ToPagedResultAsync<Product, ProductDto>(search.PaginationParams, _mapper);

        return result;
    }

    public async Task UpdateProductQuantityFromCartAsync(long cartId, long productId, int quantity)
    {
        var entity = await _productCartRepository
            .Table
            .FirstOrDefaultAsync(pc =>
                pc.CartId == cartId &&
                pc.ProductId == productId);
        if (entity == null) throw new Exception("Product not found in cart");

        if (quantity <= 0)
        {
            await _productCartRepository.DeleteAsync(entity.Id);
        }
        else
        {
            entity.Quantity = quantity;
        }

        await _productCartRepository.UpdateAsync(entity);
    }
}
