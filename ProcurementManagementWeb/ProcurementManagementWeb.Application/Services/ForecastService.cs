using Microsoft.Extensions.Logging;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Application.Interfaces.Repositories;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Application.Models.Ml;
using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Application.Services;

/// <summary>
/// Класс реализует методы сервиса прогноза потребностей в закупках.
/// </summary>
public class ForecastService : IForecastService
{
    private readonly IPurchaseHistoryProvider _historyProvider;
    private readonly IForecastProvider _forecastProvider;
    private readonly IProductRepository _productRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly ICurrentUserContext _currentUser;
    private readonly ILogger<ForecastService> _logger;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="historyProvider">Провайдер истории закупок.</param>
    /// <param name="forecastProvider">Провайдер ML-прогноза.</param>
    /// <param name="productRepository">Репозиторий товаров.</param>
    /// <param name="departmentRepository">Репозиторий отделов.</param>
    /// <param name="currentUser">Контекст текущего пользователя.</param>
    /// <param name="logger">Логгер.</param>
    public ForecastService(IPurchaseHistoryProvider historyProvider,
        IForecastProvider forecastProvider,
        IProductRepository productRepository,
        IDepartmentRepository departmentRepository,
        ICurrentUserContext currentUser,
        ILogger<ForecastService> logger)
    {
        _historyProvider = historyProvider;
        _forecastProvider = forecastProvider;
        _productRepository = productRepository;
        _departmentRepository = departmentRepository;
        _currentUser = currentUser;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<ForecastOutput> GetForecastAsync(int productId, CancellationToken cancellationToken = default)
    {
        try
        {
            if (productId <= 0)
            {
                throw new InvalidOperationException("Ошибка при построении прогноза: " +
                                                    $"некорректный Id товара. ProductId: {productId}.");
            }

            ProductEntity? product = await _productRepository.GetProductByIdAsync(productId, cancellationToken);

            if (product is null)
            {
                throw new KeyNotFoundException("Ошибка при построении прогноза: " +
                                               $"товар не найден. ProductId: {productId}.");
            }

            DepartmentEntity? department = await _departmentRepository
                .GetDepartmentByIdAsync(_currentUser.DepartmentId, cancellationToken);

            if (department is null)
            {
                throw new KeyNotFoundException("Ошибка при построении прогноза: " +
                                               $"отдел не найден. DepartmentId: {_currentUser.DepartmentId}.");
            }

            IReadOnlyList<PurchaseHistoryPoint> points = await _historyProvider.GetHistoryAsync(department.Code,
                product.Code, cancellationToken);

            if (points.Count < _forecastProvider.MinimumObservations)
            {
                throw new InvalidOperationException(
                    $"Ошибка при построении прогноза: " +
                    $"недостаточно исторических данных. DepartmentCode: {department.Code}. " +
                    $"ProductCode: {product.Code}. Observations: {points.Count}. " +
                    $"Required: {_forecastProvider.MinimumObservations}.");
            }

            IReadOnlyList<double> predictions = await _forecastProvider.PredictAsync(points, 1, cancellationToken);

            if (!predictions.Any())
            {
                throw new InvalidOperationException("Ошибка при построении прогноза: " +
                                                    "провайдер не вернут прогнозных значений.");
            }

            int quantity = (int)Math.Round(predictions[0], MidpointRounding.AwayFromZero);

            DateTime nextMonth = DateTime.UtcNow.AddMonths(1);

            ForecastOutput result = new()
            {
                DepartmentCode = department.Code,
                DepartmentName = department.Name,
                ProductId = product.Id,
                ProductCode = product.Code,
                ProductName = product.Name,
                CurrentPrice = product.Price,
                ForecastYear = nextMonth.Year,
                ForecastMonth = nextMonth.Month,
                ForecastQuantity = quantity,
                EstimatedCost = quantity * product.Price,
                History = points
                    .Select(p => new ForecastHistoryPointOutput
                    {
                        Year = p.Year,
                        Month = p.Month,
                        Quantity = p.Quantity
                    })
                    .ToList()
            };

            return result;
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }
}