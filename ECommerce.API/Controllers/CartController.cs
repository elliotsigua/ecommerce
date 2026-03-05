using ECommerce.Application.ServiceInterfaces;
using ECommerce.Model.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class CartController(
    ICartService cartService,
    ILogger<CartController> logger) : ControllerBase
{
    private readonly ICartService _cartService = cartService;
    private readonly ILogger<CartController> _logger = logger;

    [HttpPost]
    public async Task<IActionResult> CreateCart([FromBody] CartCreateDto payload)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var cartId = await _cartService.AddAsync(payload);
        return Ok(cartId);
    }

    [HttpGet("{cartId:long}/products")]
    public async Task<IActionResult> SearchProducts(long cartId, [FromQuery] ProductSearchDto search)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _cartService.SearchProductsAsync(cartId, search);
        return Ok(result);
    }

    [HttpPost("{cartId:long}/products/{productId:long}")]
    public async Task<IActionResult> AddProduct(long cartId, long productId)
    {
        await _cartService.AddProductToCartAsync(cartId, productId);
        return NoContent();
    }

    [HttpPatch("{cartId:long}/products/{productId:long}")]
    public async Task<IActionResult> UpdateProductQuantity(long cartId, long productId, [FromBody] UpdateProductQuantityDto payload)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await _cartService.UpdateProductQuantityFromCartAsync(cartId, productId, payload.Quantity);
        return NoContent();
    }

    [HttpDelete("{cartId:long}/products/{productId:long}")]
    public async Task<IActionResult> DeleteProduct(long cartId, long productId)
    {
        await _cartService.DeleteProductFromCartAsync(cartId, productId);
        return NoContent();
    }
}
