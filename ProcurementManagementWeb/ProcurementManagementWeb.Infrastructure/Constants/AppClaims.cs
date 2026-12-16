namespace ProcurementManagementWeb.Infrastructure.Constants;

/// <summary>
/// Название сведений о пользователе.
/// </summary>
public static class AppClaims
{
    /// <summary>
    /// Claim с Id отдела пользователя.
    /// </summary>
    public const string DepartmentId = "department_id";

    /// <summary>
    /// Claim с названием отдела.
    /// </summary>
    public const string DepartmentName = "department_name";

    /// <summary>
    /// Claim с именем пользователя.
    /// </summary>
    public const string FirstName = "first_name";

    /// <summary>
    /// Claim с ФИО пользователя.
    /// </summary>
    public const string UserFullName = "user_full_name";

    /// <summary>
    /// Claim с фамилией пользователя.
    /// </summary>
    public const string LastName = "last_name";
}