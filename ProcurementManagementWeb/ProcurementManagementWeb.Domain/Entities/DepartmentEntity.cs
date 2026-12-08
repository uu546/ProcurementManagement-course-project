namespace ProcurementManagementWeb.Domain.Entities;

/// <summary>
/// Класс отдела сопоставляется с таблицей catalog.Departments.
/// </summary>
public class DepartmentEntity
{
    /// <summary>
    /// PK.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Номер отдела. Неизменяемый, по нему связывается история закупок для ML.
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// Наименование отдела.
    /// </summary>
    public string Name { get; set; } = null!;
}