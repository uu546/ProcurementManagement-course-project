using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcurementManagementWeb.Application.Dto.Input.Department;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Application.Interfaces.Services;

namespace ProcurementManagementWeb.Api.Controllers;

/// <summary>
/// Контроллер отделов.
/// </summary>
[Route("api/department")]
[Authorize]
[ApiController]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    /// <summary>
    /// Конструктор.
    /// </summary>
    public DepartmentController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    /// <summary>
    /// Метод получает список отделов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список отделов.</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetDepartmentsAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<DepartmentOutput> result = await _departmentService.GetDepartmentsAsync(cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Метод получает отдел по Id.
    /// </summary>
    /// <param name="departmentId">Id отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Данные отдела.</returns>
    [HttpGet]
    [Route("{departmentId:int}")]
    public async Task<IActionResult> GetDepartmentByIdAsync([FromRoute] int departmentId,
        CancellationToken cancellationToken)
    {
        DepartmentOutput? result = await _departmentService.GetDepartmentByIdAsync(departmentId, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Метод создает отдел.
    /// </summary>
    /// <param name="input">Данные отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreateDepartmentAsync([FromBody] CreateDepartmentInput input,
        CancellationToken cancellationToken)
    {
        await _departmentService.CreateDepartmentAsync(input, cancellationToken);

        return StatusCode(StatusCodes.Status201Created);
    }

    /// <summary>
    /// Метод обновляет отдел.
    /// </summary>
    /// <param name="input">Данные отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPut]
    public async Task<IActionResult> UpdateDepartmentAsync([FromBody] UpdateDepartmentInput input,
        CancellationToken cancellationToken)
    {
        await _departmentService.UpdateDepartmentAsync(input, cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Метод удаляет отдел.
    /// </summary>
    /// <param name="departmentId">Id отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpDelete]
    [Route("{departmentId:int}")]
    public async Task<IActionResult> DeleteDepartmentAsync([FromRoute] int departmentId,
        CancellationToken cancellationToken)
    {
        await _departmentService.DeleteDepartmentAsync(departmentId, cancellationToken);

        return NoContent();
    }
}