namespace ProcurementManagementWeb.Infrastructure.Ml;

/// <summary>
/// Класс параметров метода Хольта-Уинтерса из конфигурации (секция Ml:HoltWinters).
/// </summary>
public class HoltWintersOptions
{
    /// <summary>
    /// Длина сезонного периода в месяцах.
    /// </summary>
    public int SeasonLength { get; set; } = 12;

    /// <summary>
    /// Минимальное число полных сезонов, необходимое для обучения.
    /// </summary>
    public int MinimumSeasons { get; set; } = 2;

    /// <summary>
    /// Коэффициент сглаживания уровня (alpha), 0..1.
    /// </summary>
    public double Alpha { get; set; } = 0.3;

    /// <summary>
    /// Коэффициент сглаживания тренда (beta), 0..1.
    /// </summary>
    public double Beta { get; set; } = 0.05;

    /// <summary>
    /// Коэффициент сглаживания сезонной составляющей (gamma), 0..1.
    /// </summary>
    public double Gamma { get; set; } = 0.3;
}