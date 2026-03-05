using ECommerce.Application.ServiceInterfaces;
using ECommerce.Model.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductController(
    IProductService productService,
    ILogger<ProductController> logger) : ControllerBase
{
    private readonly IProductService _productService = productService;
    private readonly ILogger<ProductController> _logger = logger;

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var result = await _productService.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] ProductSearchDto search)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _productService.SearchAsync(search);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] ProductCreateDto[] payloads)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (payloads.Length == 0)
            return BadRequest(new { message = "At least one product payload is required." });

        var ids = await _productService.AddAsync(payloads);
        return StatusCode(StatusCodes.Status201Created, new { ids });
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(long id, [FromBody] ProductUpdateDto payload)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _productService.UpdateAsync(id, payload);
        return Ok(result);
    }

    [HttpDelete]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete([FromBody] long[] ids)
    {
        if (ids.Length == 0)
            return BadRequest(new { message = "At least one id is required." });

        var deleted = await _productService.DeleteAsync(ids);
        return Ok(new { deleted });
    }
}
