namespace ProcurementManagementWeb.Infrastructure.Ml;

/// <summary>
/// Состояние обученной модели Хольта–Уинтерса.
/// </summary>
/// <param name="Level">Уровень ряда.</param>
/// <param name="Trend">Тренд за месяц.</param>
/// <param name="Seasonal">Сезонные индексы по фазам периода.</param>
public sealed class HoltWintersState
{
    public double Level { get; set; }
    public double Trend { get; set; }
    public double[] Seasonal { get; set; }
}