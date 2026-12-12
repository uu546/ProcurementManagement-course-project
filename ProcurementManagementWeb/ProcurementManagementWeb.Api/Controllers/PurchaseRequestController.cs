using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcurementManagementWeb.Application.Dto.Input.PurchaseRequest;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Domain.Enums;

namespace ProcurementManagementWeb.Api.Controllers;

/// <summary>
/// Контроллер заявок на закупку.
/// </summary>
[Route("api/purchase-request")]
[Authorize]
[ApiController]
public class PurchaseRequestController : ControllerBase
{
    private readonly IPurchaseRequestService _purchaseRequestService;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="purchaseRequestService">Сервис заявок.</param>
    public PurchaseRequestController(IPurchaseRequestService purchaseRequestService)
    {
        _purchaseRequestService = purchaseRequestService;
    }

    /// <summary>
    /// Метод получает список заявок своего отдела.
    /// </summary>
    /// <param name="statusEnum">Статус для фильтрации.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список заявок.</returns>
    [HttpGet]
    public async Task<IActionResult> GetPurchaseRequestsAsync(
        [FromQuery] PurchaseRequestStatusEnum? status, CancellationToken cancellationToken)
    {
        IReadOnlyList<PurchaseRequestOutput> result = await _purchaseRequestService
            .GetPurchaseRequestsByDepartmentAsync(status, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Метод получает заявку по Id.
    /// </summary>
    /// <param name="purchaseRequestId">Id заявки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Данные заявки.</returns>
    [HttpGet]
    [Route("{purchaseRequestId:int}")]
    public async Task<IActionResult> GetPurchaseRequestByIdAsync([FromRoute] int purchaseRequestId,
        CancellationToken cancellationToken)
    {
        PurchaseRequestOutput result = await _purchaseRequestService
            .GetPurchaseRequestByIdAsync(purchaseRequestId, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Метод создает заявку (для сотрудников).
    /// </summary>
    /// <param name="input">Входная модель.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost]
    public async Task<IActionResult> CreatePurchaseRequestByEmployeeAsync([FromBody] CreatePurchaseRequestInput input,
        CancellationToken cancellationToken)
    {
        await _purchaseRequestService.CreatePurchaseRequestByEmployeeAsync(input, cancellationToken);

        return StatusCode(StatusCodes.Status201Created);
    }
}