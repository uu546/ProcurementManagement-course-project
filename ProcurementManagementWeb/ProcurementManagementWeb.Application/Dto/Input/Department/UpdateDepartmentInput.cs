namespace ProcurementManagementWeb.Application.Dto.Input.Department;

/// <summary>
/// Класс входной модели обновления отдела.
/// </summary>
public class UpdateDepartmentInput
{
    /// <summary>
    /// Id отдела.
    /// </summary>
    public int DepartmentId { get; set; }

    /// <summary>
    /// Наименование отдела.
    /// </summary>
    public required string Name { get; set; }
}
