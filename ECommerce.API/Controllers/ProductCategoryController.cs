using ECommerce.Application.ServiceInterfaces;
using ECommerce.Model.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class ProductCategoryController(
    IProductCategoryService productCategoryService,
    ILogger<ProductCategoryController> logger) : ControllerBase
{
    private readonly IProductCategoryService _productCategoryService = productCategoryService;
    private readonly ILogger<ProductCategoryController> _logger = logger;

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var result = await _productCategoryService.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] ProductCategorySearchDto search)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _productCategoryService.SearchAsync(search);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] ProductCategoryCreateDto[] payloads)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (payloads.Length == 0)
            return BadRequest(new { message = "At least one category payload is required." });

        var ids = await _productCategoryService.AddAsync(payloads);
        return StatusCode(StatusCodes.Status201Created, new { ids });
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(long id, [FromBody] ProductCategoryUpdateDto payload)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _productCategoryService.UpdateAsync(id, payload);
        return Ok(result);
    }

    [HttpDelete]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete([FromBody] long[] ids)
    {
        if (ids.Length == 0)
            return BadRequest(new { message = "At least one id is required." });

        var deleted = await _productCategoryService.DeleteAsync(ids);
        return Ok(new { deleted });
    }
}
