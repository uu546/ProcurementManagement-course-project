namespace ProcurementManagementWeb.Application.Interfaces.Services
{
    /// <summary>
    /// Интерфейс контекста текущего авторизованного пользователя.
    /// </summary>
    public interface ICurrentUserContext
    {
        /// <summary>
        /// Id пользователя.
        /// </summary>
        int UserId { get; }

        /// <summary>
        /// Id отдела пользователя.
        /// </summary>
        int DepartmentId { get; }

        /// <summary>
        /// ФИО пользователя.
        /// </summary>
        public string UserFullName { get; }

        /// <summary>
        /// Email пользователя.
        /// </summary>
        string Email { get; }

        /// <summary>
        /// Метод проверяет наличие роли у текущего пользователя.
        /// </summary>
        /// <param name="role">Название роли.</param>
        /// <returns>Признак наличия роли.</returns>
        bool CheckRole(string role);
    }
}