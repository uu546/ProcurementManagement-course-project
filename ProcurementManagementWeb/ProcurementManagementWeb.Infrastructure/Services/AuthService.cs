using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProcurementManagementWeb.Application.Constants;
using ProcurementManagementWeb.Application.Interfaces.Repositories;
using ProcurementManagementWeb.Domain.Entities;
using ProcurementManagementWeb.Infrastructure.Data;
using ProcurementManagementWeb.Infrastructure.Helpers;
using ProcurementManagementWeb.Infrastructure.Identity;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Input;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Output;
using ProcurementManagementWeb.Infrastructure.Interfaces;
using System.Data;

namespace ProcurementManagementWeb.Infrastructure.Services;

/// <summary>
/// Класс реализует методы сервиса аутентификации пользователей.
/// </summary>
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;
    private readonly ApplicationDbContext _db;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IValidator<UserSignUpInput> _signUpValidator;
    private readonly IValidator<UserSignInInput> _signInValidator;

    /// <summary>
    /// Конструктор сервиса аутентификации.
    /// </summary>
    /// <param name="userManager">Менеджер пользователей.</param>
    /// <param name="configuration">Конфигурация.</param>
    /// <param name="tokenService">Сервис токенов.</param>
    /// <param name="logger">Логгер.</param>
    /// <param name="db">Класс контекста Ef.</param>
    /// <param name="departmentRepository">Репозиторий отделов.</param>
    /// <param name="signUpValidator">Валидатор данных регистрации.</param>
    /// <param name="signInValidator">Валидатор данных входа.</param>
    public AuthService(UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILogger<AuthService> logger,
        ApplicationDbContext db,
        IDepartmentRepository departmentRepository,
          IValidator<UserSignUpInput> signUpValidator,
        IValidator<UserSignInInput> signInValidator)
    {
        _userManager = userManager;
        _configuration = configuration;
        _logger = logger;
        _db = db;
        _departmentRepository = departmentRepository;
        _signUpValidator = signUpValidator;
        _signInValidator = signInValidator;
    }

    /// <inheritdoc />
    public async Task<UserSignUpOutput> SignUpAsync(UserSignUpInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        ValidationResult validationResult = await _signUpValidator.ValidateAsync(input, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new InvalidOperationException("Ошибка при регистрации: " +
                string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted,
            cancellationToken);

        try
        {
            DepartmentEntity? department = await _departmentRepository.GetDepartmentByIdAsync(input.DepartmentId,
                cancellationToken);

            if (department is null)
            {
                throw new InvalidOperationException("Ошибка при регистрации: " +
                                                    $"отдел не найден. DepartmentId: {input.DepartmentId}.");
            }

            ApplicationUser? existing = await _userManager.FindByEmailAsync(input.Email);

            if (existing is not null)
            {
                throw new InvalidOperationException("Ошибка при регистрации: " +
                                                    $"email уже занят. Email: {input.Email}.");
            }

            ApplicationUser user = new ApplicationUser
            {
                Email = input.Email,
                UserName = input.Email,
                FirstName = input.FirstName,
                LastName = input.LastName,
                DepartmentId = input.DepartmentId,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,

            };

            IdentityResult createResult = await _userManager.CreateAsync(user, input.Password);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException($"Ошибка при создании пользователя {input.Email}.");
            }

            IdentityResult roleResult = await _userManager.AddToRoleAsync(user, AppRoles.Employee);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException($"Ошибка при назначении роли пользователю {input.Email}.");
            }

            await transaction.CommitAsync(cancellationToken);

            UserSignUpOutput result = new UserSignUpOutput
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            };

            return result;
        }

        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);

            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task<UserTokensOutput> SignInAsync(UserSignInInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        ValidationResult validationResult = await _signInValidator.ValidateAsync(input, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new InvalidOperationException("Ошибка при входе: " +
                string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            ApplicationUser? user = await _userManager.Users
                .Include(d => d.DepartmentEntity)
                .FirstOrDefaultAsync(u => u.Email == input.Email, cancellationToken);
            
            if (user is null)
            {
                throw new InvalidOperationException("Ошибка при входе: неверный логин или пароль.");
            }

            bool isPasswordValid = await _userManager.CheckPasswordAsync(user, input.Password!);

            if (!isPasswordValid)
            {
                throw new InvalidOperationException("Ошибка при входе: неверный логин или пароль.");
            }

            IList<string> userRoles = await _userManager.GetRolesAsync(user);

            string accessToken = _configuration.GenerateAccessToken(user, userRoles);

            user.RefreshToken = _configuration.GenerateRefreshToken();
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddMinutes(_configuration.GetSection(
                "Jwt:RefreshTokenValidityInMinutes").Get<int>());

            await _userManager.UpdateAsync(user);

            UserTokensOutput result = new UserTokensOutput
            {
                AccessToken = accessToken,
                RefreshToken = user.RefreshToken
            };

            return result;
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task LogoutAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            ApplicationUser? user = await _userManager.FindByIdAsync(userId.ToString());

            if (user is null)
            {
                throw new KeyNotFoundException("Ошибка при выходе: " +
                                               $"пользователь не найден. UserId: {userId}.");
            }

            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;

            IdentityResult result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Ошибка при выходе: не удалось отозвать refresh-токен. " +
                                                    $"UserId: {userId}.");
            }
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
    }
}