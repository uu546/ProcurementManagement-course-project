using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcurementManagementWeb.Application.Dto.Input.Approval;
using ProcurementManagementWeb.Application.Interfaces.Services;

namespace ProcurementManagementWeb.Api.Controllers;

[Route("api/approval")]
[Authorize]
[ApiController]
public class ApprovalController : ControllerBase
{
    private readonly IApprovalService _approvalService;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="approvalService">Сервис согласования заявок.</param>
    public ApprovalController(IApprovalService approvalService)
    {
        _approvalService = approvalService;
    }

    /// <summary>
    /// Метод согласовывает заявку на покупку.
    /// </summary>
    /// <param name="purchaseRequestId">Id заявки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost]
    [Route("{purchaseRequestId:int}/approve")]
    public async Task<IActionResult> ApprovePurchaseRequestAsync([FromRoute] int purchaseRequestId,
        CancellationToken cancellationToken = default)
    {
        await _approvalService.ApprovePurchaseRequestAsync(purchaseRequestId, cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Метод отклоняет заявку с обязательным комментарием.
    /// </summary>
    /// <param name="purchaseRequestId">Id заявки.</param>
    /// <param name="input">Данные отклонения.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost]
    [Route("{purchaseRequestId:int}/reject")]
    public async Task<IActionResult> RejectPurchaseRequestAsync([FromRoute] int purchaseRequestId,
        [FromBody] RejectPurchaseRequestInput input, CancellationToken cancellationToken = default)
    {
        await _approvalService.RejectPurchaseRequestAsync(purchaseRequestId, input, cancellationToken);

        return NoContent();
    }
}
