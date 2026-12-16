using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ProcurementManagementWeb.Infrastructure.Constants;
using ProcurementManagementWeb.Infrastructure.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ProcurementManagementWeb.Infrastructure.Helpers;

/// <summary>
/// Класс помощник для работы с токенами.
/// </summary>
public static class TokenHelper
{
    /// <summary>
    /// Метод генерирует токен доступа.
    /// </summary>
    /// <param name="configuration">Конфигурация.</param>
    /// <param name="user">Пользователь.</param>
    /// <param name="roles">Роли пользователя.</param>
    /// <returns>Токен доступа.</returns>
    public static string GenerateAccessToken(this IConfiguration configuration, ApplicationUser user,
        IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(AppClaims.DepartmentId, user.DepartmentId.ToString()),
            new(AppClaims.DepartmentName, user.DepartmentEntity!.Name),
            new(AppClaims.FirstName, user.FirstName),
            new(AppClaims.LastName, user.LastName),
            new(AppClaims.UserFullName, $"{user.LastName} {user.FirstName}")
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"]!));
        var tokenValidityInMinutes = configuration.GetSection("Jwt:TokenValidityInMinutes").Get<int>();
        var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

        var tokenOptions = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            expires: DateTime.UtcNow.AddMinutes(tokenValidityInMinutes),
            claims: claims,
            signingCredentials: signinCredentials);

        string? tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);

        return tokenString;
    }

    /// <summary>
    /// Метод генерирует токен обновления.
    /// </summary>
    /// <param name="configuration">Конфигурация.</param>
    /// <returns>Токен обновления.</returns>
    public static string GenerateRefreshToken(this IConfiguration configuration)
    {
        var randomNumber = new byte[64];

        using (var random = RandomNumberGenerator.Create())
        {
            random.GetBytes(randomNumber);

            return Convert.ToBase64String(randomNumber);
        }
    }

    /// <summary>
    /// Метод получает информацию о пользователе из просроченного токена доступа.
    /// </summary>
    /// <param name="configuration">Конфигурация.</param>
    /// <param name="accessToken">Токен доступа.</param>
    /// <returns>Сведения пользователя.</returns>
    public static ClaimsPrincipal GetPrincipalFromExpiredToken(this IConfiguration configuration,
        string? accessToken)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"]!)),
            ValidateLifetime = false
        };

        var tokenHandler = new JwtSecurityTokenHandler();

        SecurityToken securityToken;

        var principal = tokenHandler.ValidateToken(accessToken, tokenValidationParameters, out securityToken);

        var jwtSecurityToken = securityToken as JwtSecurityToken;

        if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,
            StringComparison.InvariantCultureIgnoreCase))
        {
            throw new SecurityTokenException("Невалидный токен");
        }

        return principal;
    }
}
