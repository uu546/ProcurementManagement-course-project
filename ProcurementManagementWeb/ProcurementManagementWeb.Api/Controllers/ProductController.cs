using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcurementManagementWeb.Application.Dto.Input.Product;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Application.Interfaces.Services;

namespace ProcurementManagementWeb.Api.Controllers;

/// <summary>
/// Контроллер товаров.
/// </summary>
[Route("api/product")]
[Authorize]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    /// <summary>
    /// Конструктор.
    /// </summary>
    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Метод получает список товаров.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список товаров.</returns>
    [HttpGet]
    public async Task<IActionResult> GetProductsAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<ProductOutput> result = await _productService.GetProductsAsync(cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Метод получает товар по Id.
    /// </summary>
    /// <param name="productId">Id товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Данные товара.</returns>
    [HttpGet]
    [Route("{productId:int}")]
    public async Task<IActionResult> GetProductByIdAsync(int productId, CancellationToken cancellationToken)
    {
        ProductOutput? result = await _productService.GetProductByIdAsync(productId, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Метод создает товар.
    /// </summary>
    /// <param name="input">Данные товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost]
    public async Task<IActionResult> CreateProductAsync([FromBody] CreateProductInput input,
        CancellationToken cancellationToken)
    {
        await _productService.CreateProductAsync(input, cancellationToken);

        return StatusCode(StatusCodes.Status201Created);
    }

    /// <summary>
    /// Метод обновляет товар.
    /// </summary>
    /// <param name="input">Данные товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param
    [HttpPut]
    public async Task<IActionResult> UpdateProductAsync([FromBody] UpdateProductInput input,
        CancellationToken cancellationToken)
    {
        await _productService.UpdateProductAsync(input, cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Метод удаляет товар. 
    /// </summary>
    /// <param name="productId">Id товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpDelete]
    [Route("{productId:int}")]
    public async Task<IActionResult> DeleteProductAsync([FromRoute] int productId, CancellationToken cancellationToken)
    {
        await _productService.DeleteProductAsync(productId, cancellationToken);

        return NoContent();
    }
}