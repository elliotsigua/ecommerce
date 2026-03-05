using AutoMapper;
using ECommerce.Application.ServiceInterfaces;
using ECommerce.Core.Extensions;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Repositories;
using ECommerce.Model.Dto;
using ECommerce.Model.Pagination;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Services;

public class ProductCategoryService(
    IRepository<ProductCategory> _productCategoryRepository,
    IMapper mapper,
    ILogger<ProductCategoryService> logger) : IProductCategoryService
{
    private readonly IRepository<ProductCategory> _productCategoryRepository = _productCategoryRepository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<ProductCategoryService> _logger = logger;

    public async Task<List<long>> AddAsync(params ProductCategoryCreateDto[] payloads)
    {
        var entities = _mapper.Map<ProductCategory[]>(payloads);
        var entityIds = await _productCategoryRepository.AddAsync(entities);

        return [.. entityIds];
    }

    public async Task<long[]> DeleteAsync(params long[] entityIds)
    {
        return await _productCategoryRepository.DeleteAsync(entityIds);
    }

    public async Task<ProductCategoryDto> GetByIdAsync(long entityId)
    {
        var productCategory = await _productCategoryRepository.GetById(entityId);
        var result = _mapper.Map<ProductCategoryDto>(productCategory);

        return result;
    }

    public async Task<PagedResult<ProductCategoryDto>> SearchAsync(ProductCategorySearchDto search)
    {
        var productCategories = await _productCategoryRepository.Table
            .WhereIf(!string.IsNullOrWhiteSpace(search.Name), p => p.Name == search.Name)
            .ToPagedResultAsync<ProductCategory, ProductCategoryDto>(search.PaginationParams, _mapper);

        return productCategories;
    }

    public async Task<ProductCategoryDto> UpdateAsync(long entityId, ProductCategoryUpdateDto payload)
    {
        var entity = _mapper.Map<ProductCategory>(payload);

        entity.Id = entityId;
        var updatedProductCategories = await _productCategoryRepository.UpdateAsync(entity);
        if (updatedProductCategories.IsNullOrEmpty()) return null!;

        var updatedProductCategory = _mapper.Map<ProductCategoryDto>(updatedProductCategories.FirstOrDefault());

        return updatedProductCategory;
    }
}
