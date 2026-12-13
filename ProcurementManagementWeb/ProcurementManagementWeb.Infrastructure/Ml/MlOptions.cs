namespace ProcurementManagementWeb.Infrastructure.Ml;

/// <summary>
/// Параметры ML-модуля из конфигурации (секция Ml).
/// </summary>
public class MlOptions
{
    /// <summary>
    /// Путь к CSV истории относительно каталога сборки.
    /// </summary>
    public string HistoryCsvPath { get; set; } = "Data/Ml/purchase_history.csv";
}
