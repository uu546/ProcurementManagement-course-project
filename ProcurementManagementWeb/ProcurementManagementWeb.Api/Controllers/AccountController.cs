using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Input;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Output;
using ProcurementManagementWeb.Infrastructure.Interfaces;
using System.Security.Claims;

namespace ProcurementManagementWeb.Api.Controllers;

/// <summary>
/// Контроллер авторизации регистрации пользователей.
/// </summary>
[Route("api/account")]
[ApiController]
public class AccountController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ITokenService _tokenService;

    /// <summary>
    /// Конструктор контроллера аутентификации.
    /// </summary>
    /// <param name="authService">Сервис аутентификации.</param>
    /// <param name="tokenService">Сервис токенов.</param>
    public AccountController(IAuthService authService,
        ITokenService tokenService)
    {
        _authService = authService;
        _tokenService = tokenService;
    }

    /// <summary>
    /// Метод регистрирует сотрудника.
    /// </summary>
    /// <param name="input">Данные регистрации.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Данные пользователя.</returns>
    [HttpPost("signup")]
    [AllowAnonymous]
    public async Task<IActionResult> SignUpAsync([FromBody] UserSignUpInput input, CancellationToken cancellationToken)
    {
        UserSignUpOutput result = await _authService.SignUpAsync(input, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Метод аутентифицирует сотрудника.
    /// </summary>
    /// <param name="input">Данные входа.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Пара токенов.</returns>
    [HttpPost("signin")]
    [AllowAnonymous]
    public async Task<IActionResult> SignInAsync([FromBody] UserSignInInput input, CancellationToken cancellationToken)
    {
        UserTokensOutput result = await _authService.SignInAsync(input, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Метод обновляет токены сотрудника (accessToken и refreshToken).
    /// </summary>
    /// <param name="input">Входная модель.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Выходная модель.</returns>
    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] UserRefreshTokenInput input,
        CancellationToken cancellationToken)
    {
        UserTokensOutput result = await _tokenService.RefreshTokenAsync(input, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Метод выходит из аккаунта сотрудника.
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> LogoutAsync(CancellationToken cancellationToken)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
     
        await _authService.LogoutAsync(userId, cancellationToken);

        return NoContent();
    }
}

