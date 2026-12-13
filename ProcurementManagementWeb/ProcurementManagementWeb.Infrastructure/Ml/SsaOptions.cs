namespace ProcurementManagementWeb.Infrastructure.Ml;

/// <summary>
/// Параметры SSA-прогнозирования из конфигурации (секция Ml:Ssa).
/// </summary>
public class SsaOptions
{
    /// <summary>
    /// Длина окна траекторной матрицы (L).
    /// </summary>
    public int WindowSize { get; set; } = 6;

    /// <summary>
    /// Длина буфера ряда; должен быть не меньше WindowSize + 1.
    /// </summary>
    public int SeriesLength { get; set; } = 12;

    /// <summary>
    /// Горизонт прогноза в месяцах.
    /// </summary>
    public int Horizon { get; set; } = 1;
}
