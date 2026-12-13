namespace ProcurementManagementWeb.Infrastructure.Ml;

/// <summary>
/// Наблюдение временного ряда для SSA.
/// </summary>
public class SsaObservation
{
    /// <summary>
    /// Количество закупок за месяц.
    /// </summary>
    public float Quantity { get; set; }
}

/// <summary>
/// Результат SSA-прогноза.
/// </summary>
public class SsaPrediction
{
    /// <summary>
    /// Прогнозные значения на горизонт.
    /// </summary>
    public float[] Forecast { get; set; } = [];
}
