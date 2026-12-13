using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Application.Interfaces.Services;

namespace ProcurementManagementWeb.Api.Controllers;

/// <summary>
/// Контроллер прогноза потребностей в закупках.
/// </summary>
[Route("api/forecast")]
[Authorize]
[ApiController]
public class ForecastController : ControllerBase
{
    private readonly IForecastService _forecastService;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="forecastService">Сервис прогноза.</param>
    public ForecastController(IForecastService forecastService)
    {
        _forecastService = forecastService;
    }

    /// <summary>
    /// Метод получает прогноз по товару для отдела текущего пользователя.
    /// </summary>
    /// <param name="productId">Id товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Прогноз, история и ориентировочная стоимость.</returns>
    [HttpGet]
    [Route("{productId:int}")]
    public async Task<IActionResult> GetForecastAsync([FromRoute] int productId,
        CancellationToken cancellationToken)
    {
        ForecastOutput result = await _forecastService.GetForecastAsync(productId, cancellationToken);

        return Ok(result);
    }
}
