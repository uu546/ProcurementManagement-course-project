using ProcurementManagementWeb.Infrastructure.Identity.Dto.Input;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Output;
using ProcurementManagementWeb.IntegrationTests.Infrastructure;
using System.Net;

namespace ProcurementManagementWeb.IntegrationTests;

/// <summary>
/// Интеграционные тесты аутентификации.
/// </summary>
public class AuthFlowTests : IntegrationTestBase
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="fixture">Фикстура коллекции.</param>
    public AuthFlowTests(ApiFixture fixture) : base(fixture)
    {
    }

    /// <summary>
    /// Регистрация, вход, обновление токенов и ротация refresh.
    /// </summary>
    [Fact]
    public async Task SignUp_SignIn_Refresh_RotationFlow_Works()
    {
        int departmentId = await GetDepartmentIdAsync("IT");

        HttpResponseMessage signUp = await Client.PostAsJsonAsync(
            "/api/account/signup", new UserSignUpInput
            {
                Email = "new.it@demo.local",
                Password = "Demo#12345",
                PasswordConfirm = "Demo#12345",
                FirstName = "Новый",
                LastName = "Сотрудник",
                DepartmentId = departmentId
            });

        Assert.Equal(HttpStatusCode.OK, signUp.StatusCode);

        HttpResponseMessage signIn = await Client.PostAsJsonAsync("/api/account/signin",
            new UserSignInInput { Email = "new.it@demo.local", Password = "Demo#12345" });

        UserTokensOutput first = (await signIn.Content.ReadFromJsonAsync<UserTokensOutput>())!;

        HttpResponseMessage refresh = await Client.PostAsJsonAsync("/api/account/refresh-token",
            new UserRefreshTokenInput { AccessToken = first.AccessToken, RefreshToken = first.RefreshToken });

        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);

        HttpResponseMessage reused = await Client.PostAsJsonAsync("/api/account/refresh-token",
            new UserRefreshTokenInput { AccessToken = first.AccessToken, RefreshToken = first.RefreshToken });

        Assert.Equal(HttpStatusCode.BadRequest, reused.StatusCode);
    }
}