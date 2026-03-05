using AutoMapper;
using ECommerce.Application.ServiceInterfaces;
using ECommerce.Core.Extensions;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Repositories;
using ECommerce.Model.Dto;
using ECommerce.Model.Pagination;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Services;

public class ProductService(
    IRepository<Product> productRepository,
    IMapper mapper,
    ILogger<ProductService> logger) : IProductService
{
    private readonly IRepository<Product> _productRepository = productRepository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<ProductService> _logger = logger;

    public async Task<List<long>> AddAsync(params ProductCreateDto[] payloads)
    {
        var entities = _mapper.Map<Product[]>(payloads);
        var entityIds = await _productRepository.AddAsync(entities);

        return [.. entityIds];
    }

    public async Task<long[]> DeleteAsync(params long[] entityIds)
    {
        return await _productRepository.DeleteAsync(entityIds);
    }

    public async Task<ProductDetailDto> GetByIdAsync(long entityId)
    {
        var product = await _productRepository.GetById(entityId);
        var result = _mapper.Map<ProductDetailDto>(product);

        return result;
    }

    public async Task<PagedResult<ProductDto>> SearchAsync(ProductSearchDto search)
    {
        var products = await _productRepository.Table
            .WhereIf(search.ProductCategoryId != null, p => p.ProductCategories.Any(c => c.Id == search.ProductCategoryId))
            .WhereIf(!string.IsNullOrWhiteSpace(search.Name), p => p.Name == search.Name)
            .ToPagedResultAsync<Product, ProductDto>(search.PaginationParams!, _mapper);

        return products;
    }

    public async Task<ProductDto> UpdateAsync(long entityId, ProductUpdateDto payload)
    {
        var entity = _mapper.Map<Product>(payload);

        entity.Id = entityId;
        var updatedProducts = await _productRepository.UpdateAsync(entity);
        if (updatedProducts.IsNullOrEmpty()) return null!;

        var updatedProduct = _mapper.Map<ProductDto>(updatedProducts.FirstOrDefault());

        return updatedProduct;
    }
}
