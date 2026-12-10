namespace ProcurementManagementWeb.Application.Dto.Input.Department;

/// <summary>
/// Класс входной модели создания отдела.
/// </summary>
public class CreateDepartmentInput
{
    /// <summary>
    /// Номер отдела. Неизменяемый, по нему связывается история закупок для ML.
    /// </summary>
    public required string Code { get; set; }

    /// <summary>
    /// Наименование отдела.
    /// </summary>
    public required string Name { get; set; }
}