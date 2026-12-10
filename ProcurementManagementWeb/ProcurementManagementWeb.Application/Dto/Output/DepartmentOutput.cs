namespace ProcurementManagementWeb.Application.Dto.Output;

/// <summary>
/// Класс выходной модели отдела.
/// </summary>
public class DepartmentOutput
{
    /// <summary>
    /// Id отдела.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Номер отдела. Неизменяемый, по нему связывается история закупок для ML.
    /// </summary>
    public required string Code { get; set; }

    /// <summary>
    /// Наименование отдела.
    /// </summary>
    public string Name { get; set; } = null!;
}
