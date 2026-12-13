using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Domain.Entities;
using ProcurementManagementWeb.Infrastructure.Data;
using ProcurementManagementWeb.Infrastructure.Data.Seeders;
using ProcurementManagementWeb.Infrastructure.Identity;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Input;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Output;
using System.Net.Http.Headers;

namespace ProcurementManagementWeb.IntegrationTests.Infrastructure;

/// <summary>
/// Базовый класс интеграционных тестов: чистая БД перед каждым методом.
/// </summary>
[Collection("Integration")]
public abstract class IntegrationTestBase : IAsyncLifetime
{
    private const string TruncateSql = """
        TRUNCATE TABLE
            procurement.purchase_request_items,
            procurement.purchase_requests,
            catalog.products,
            catalog.departments,
            identity."AspNetUserTokens",
            identity."AspNetUserRoles",
            identity."AspNetUserClaims",
            identity."AspNetRoleClaims",
            identity."AspNetUserLogins",
            identity."AspNetRoles",
            identity."AspNetUsers"
        RESTART IDENTITY CASCADE;
        """;

    /// <summary>
    /// Фикстура коллекции.
    /// </summary>
    protected readonly ApiFixture Fixture;

    /// <summary>
    /// HTTP-клиент тестируемого API.
    /// </summary>
    protected readonly HttpClient Client;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="fixture">Фикстура коллекции.</param>
    protected IntegrationTestBase(ApiFixture fixture)
    {
        Fixture = fixture;
        Client = fixture.Factory.CreateClient();
    }

    /// <summary>
    /// Метод очищает БД и применяет seed перед каждым тестом.
    /// </summary>
    public async ValueTask InitializeAsync()
    {
        using IServiceScope scope = Fixture.Factory.Services.CreateScope();

        ApplicationDbContext db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        RoleManager<IdentityRole<int>> roleManager =
            scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
        UserManager<ApplicationUser> userManager =
            scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.ExecuteSqlRawAsync(TruncateSql);

        await Fixture.Factory.Services.SeedRoleAsync(roleManager);
        await Fixture.Factory.Services.SeedDepartmentAsync(db);
        await Fixture.Factory.Services.SeedProductAsync(db);
        await Fixture.Factory.Services.SeedManagerAsync(db, userManager);
        await Fixture.Factory.Services.SeedEmployeeAsync(db, userManager);
    }

    /// <summary>
    /// Метод освобождает HTTP-клиент после теста.
    /// </summary>
    public ValueTask DisposeAsync()
    {
        Client.Dispose();

        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// Метод выполняет вход и возвращает access token.
    /// </summary>
    /// <param name="email">Email пользователя.</param>
    /// <param name="password">Пароль.</param>
    /// <returns>Access token.</returns>
    protected async Task<string> SignInAsync(string email, string password = "demo")
    {
        HttpResponseMessage response = await Client.PostAsJsonAsync("/api/account/signin",
            new UserSignInInput { Email = email, Password = password });

        response.EnsureSuccessStatusCode();

        UserTokensOutput tokens = (await response.Content.ReadFromJsonAsync<UserTokensOutput>())!;

        return tokens.AccessToken;
    }

    /// <summary>
    /// Метод авторизует клиент токеном.
    /// </summary>
    /// <param name="accessToken">Access token.</param>
    protected void Authorize(string accessToken)
    {
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    }

    /// <summary>
    /// Метод получает Id отдела по коду.
    /// </summary>
    /// <param name="code">Код отдела.</param>
    /// <returns>Id отдела.</returns>
    protected async Task<int> GetDepartmentIdAsync(string code)
    {
        using IServiceScope scope = Fixture.Factory.Services.CreateScope();
        ApplicationDbContext db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        int result = (await db.Departments.FirstAsync(d => d.Code == code)).Id;

        return result;
    }

    /// <summary>
    /// Метод получает Id и цену товара по коду.
    /// </summary>
    /// <param name="code">Код товара.</param>
    /// <returns>Id и цена.</returns>
    protected async Task<(int Id, decimal Price)> GetProductAsync(string code)
    {
        using IServiceScope scope = Fixture.Factory.Services.CreateScope();
        ApplicationDbContext db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        ProductEntity product = await db.Products.FirstAsync(p => p.Code == code);

        return (product.Id, product.Price);
    }

    /// <summary>
    /// Метод создаёт заявку сотрудником и возвращает её Id.
    /// </summary>
    /// <param name="employeeEmail">Email сотрудника.</param>
    /// <param name="items">Позиции заявки.</param>
    /// <returns>Id заявки.</returns>
    protected async Task<int> CreateRequestAsync(string employeeEmail,
        params (int ProductId, int Quantity, decimal Price)[] items)
    {
        Authorize(await SignInAsync(employeeEmail));

        var input = new
        {
            Items = items.Select(i => new
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                ProductUnitPrice = i.Price
            })
        };

        HttpResponseMessage createResponse = await Client.PostAsJsonAsync("/api/purchase-request", input);
        createResponse.EnsureSuccessStatusCode();

        HttpResponseMessage listResponse = await Client.GetAsync("/api/purchase-request");
        listResponse.EnsureSuccessStatusCode();

        IReadOnlyList<PurchaseRequestOutput> list =
            (await listResponse.Content.ReadFromJsonAsync<List<PurchaseRequestOutput>>())!;

        return list[0].Id;
    }

    /// <summary>
    /// Метод получает Id и цену товара по коду.
    /// </summary>
    /// <param name="code">Код товара.</param>
    /// <returns>Id и цена.</returns>
    protected async Task<string> GetRequestAsync(int requestId)
    {
        using IServiceScope scope = Fixture.Factory.Services.CreateScope();
        ApplicationDbContext db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        PurchaseRequestEntity purchase = await db.PurchaseRequests.FirstAsync(p => p.Id == requestId);

        return purchase.Status.ToString();
    }
}