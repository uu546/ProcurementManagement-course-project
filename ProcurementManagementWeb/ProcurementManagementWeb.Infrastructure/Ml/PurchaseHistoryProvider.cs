using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Application.Models.Ml;

namespace ProcurementManagementWeb.Infrastructure.Ml;

/// <summary>
/// Класс загружает и кэширует историю закупок из CSV.
/// </summary>
public class PurchaseHistoryProvider : IPurchaseHistoryProvider
{
    private const string ExpectedHeader = "DepartmentCode,ProductCode,Year,Month,Quantity";

    private readonly MlOptions _options;
    private readonly ILogger<PurchaseHistoryProvider> _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);

    private IReadOnlyList<PurchaseHistorySeries>? _cache;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="options">Параметры ML.</param>
    /// <param name="logger">Логгер.</param>
    public PurchaseHistoryProvider(IOptions<MlOptions> options, ILogger<PurchaseHistoryProvider> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PurchaseHistorySeries>> GetAllSeriesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (_cache is not null)
            {
                return _cache;
            }

            await _gate.WaitAsync(cancellationToken);

            try
            {
                _cache ??= await LoadAsync(cancellationToken);

                return _cache;
            }

            finally
            {
                _gate.Release();
            }
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PurchaseHistoryPoint>> GetHistoryAsync(string departmentCode, string productCode,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<PurchaseHistorySeries> all = await GetAllSeriesAsync(cancellationToken);

        PurchaseHistorySeries? series = all.FirstOrDefault(s =>
            s.DepartmentCode == departmentCode && s.ProductCode == productCode);

        IReadOnlyList<PurchaseHistoryPoint> result = series?.Points ?? [];

        return result;
    }

    /// <summary>
    /// Метод читает и валидирует CSV, собирает ряды.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список рядов.</returns>
    private async Task<IReadOnlyList<PurchaseHistorySeries>> LoadAsync(CancellationToken cancellationToken)
    {
        string path = Path.Combine(AppContext.BaseDirectory, _options.HistoryCsvPath);

        if (!File.Exists(path))
        {
            throw new InvalidOperationException("Ошибка при загрузке истории закупок: " +
                                                $"файл не найден. Path: {path}.");
        }

        string[] lines = await File.ReadAllLinesAsync(path, cancellationToken);

        if (lines.Length < 2 || lines[0].Trim('\uFEFF') != ExpectedHeader)
        {
            throw new InvalidOperationException("Ошибка при загрузке истории закупок: " +
                                                $"некорректный заголовок CSV. Path: {path}.");
        }

        Dictionary<(string Department, string Product), List<PurchaseHistoryPoint>> series = [];
        HashSet<(string Department, string Product, int Year, int Month)> keys = [];

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] parts = line.Split(',');

            if (parts.Length != 5)
            {
                throw new InvalidOperationException("Ошибка при загрузке истории закупок: " +
                                                    $"некорректная строка {i + 1}. Line: {line}.");
            }

            string departmentCode = parts[0].Trim().ToUpperInvariant();
            string productCode = parts[1].Trim().ToUpperInvariant();

            if (departmentCode.Length == 0 || productCode.Length == 0 ||
                !int.TryParse(parts[2], out int year) ||
                !int.TryParse(parts[3], out int month) ||
                !int.TryParse(parts[4], out int quantity) ||
                year is < 2000 or > 2100 || month is < 1 or > 12 || quantity < 0)
            {
                throw new InvalidOperationException("Ошибка при загрузке истории закупок: " +
                                                    $"некорректные значения строки {i + 1}. Line: {line}.");
            }

            if (!keys.Add((departmentCode, productCode, year, month)))
            {
                throw new InvalidOperationException("Ошибка при загрузке истории закупок: " +
                                                    $"дубль месяца строки {i + 1}. Line: {line}.");
            }

            if (!series.TryGetValue((departmentCode, productCode), out List<PurchaseHistoryPoint>? points))
            {
                points = [];
                series[(departmentCode, productCode)] = points;
            }

            PurchaseHistoryPoint temp = new PurchaseHistoryPoint
            {
                Year = year,
                Month = month,
                Quantity = quantity,
            };

            points.Add(temp);
        }

        List<PurchaseHistorySeries> result = series
            .Select(pair => new PurchaseHistorySeries(
                pair.Key.Department,
                pair.Key.Product,
                pair.Value.OrderBy(p => p.Year).ThenBy(p => p.Month).ToList()))
            .OrderBy(s => s.DepartmentCode, StringComparer.Ordinal)
            .ThenBy(s => s.ProductCode, StringComparer.Ordinal)
            .ToList();

        return result;
    }
}