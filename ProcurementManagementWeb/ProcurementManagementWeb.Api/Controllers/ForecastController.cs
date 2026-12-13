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
    private readonly IForecastBacktestService _forecastBacktestService;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="forecastService">Сервис прогноза.</param>
    /// <param name="forecastBacktestService">Сервис бэктеста прогноза.</param>
    public ForecastController(IForecastService forecastService,
        IForecastBacktestService forecastBacktestService)
    {
        _forecastService = forecastService;
        _forecastBacktestService = forecastBacktestService;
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

    /// <summary>
    /// Метод оценивает качество прогноза на holdout истории.
    /// </summary>
    /// <param name="windowSize">Окно SSA или null.</param>
    /// <param name="seriesLength">Буфер ряда или null.</param>
    /// <param name="holdout">Число точек.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Метрики по сериям.</returns>
    [HttpGet]
    [Route("backtest")]
    public async Task<IActionResult> GetBacktestAsync([FromQuery] int? windowSize,
        [FromQuery] int? seriesLength, [FromQuery] int holdout, CancellationToken cancellationToken)
    {
        BacktestOutput result = await _forecastBacktestService
            .GetBacktestAsync(windowSize, seriesLength, holdout == 0 ? 3 : holdout, cancellationToken);

        return Ok(result);
    }
}
