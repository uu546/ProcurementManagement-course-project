using System.Net;
using System.Net.Http.Json;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.IntegrationTests.Infrastructure;
using Xunit;

namespace ProcurementManagementWeb.IntegrationTests;

/// <summary>
/// Интеграционные тесты жизненного цикла заявки.
/// </summary>
public class PurchaseRequestFlowTests : IntegrationTestBase
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="fixture">Фикстура коллекции.</param>
    public PurchaseRequestFlowTests(ApiFixture fixture) : base(fixture)
    {
    }

    /// <summary>
    /// Создание заявки сотрудником: 201 и статус PendingApproval.
    /// </summary>
    [Fact]
    public async Task CreateRequest_AsEmployee_Returns201AndPending()
    {
        (int productId, decimal price) = await GetProductAsync("MON-DELL-24");

        int requestId = await CreateRequestAsync("employee.it@demo.local", (productId, 2, price));

        Authorize(await SignInAsync("employee.it@demo.local"));
        HttpResponseMessage get = await Client.GetAsync($"/api/purchase-request/{requestId}");

        PurchaseRequestOutput output = (await get.Content.ReadFromJsonAsync<PurchaseRequestOutput>())!;

        Assert.Equal("PendingApproval", output.Status);
        Assert.Equal(price, output.Items[0].ProductUnitPrice);
    }

    /// <summary>
    /// Получение заявки чужого отдела: 403.
    /// </summary>
    [Fact]
    public async Task Get_CrossDepartment_Returns403()
    {
        (int productId, decimal price) = await GetProductAsync("MON-DELL-24");
        int requestId = await CreateRequestAsync("employee.it@demo.local", (productId, 1, price));

        Authorize(await SignInAsync("employee.sales@demo.local"));
        HttpResponseMessage get = await Client.GetAsync($"/api/purchase-request/{requestId}");

        Assert.Equal(HttpStatusCode.Forbidden, get.StatusCode);
    }

    /// <summary>
    /// Получение несуществующей заявки: 404.
    /// </summary>
    [Fact]
    public async Task Get_NotFound_Returns404()
    {
        Authorize(await SignInAsync("employee.it@demo.local"));
        HttpResponseMessage get = await Client.GetAsync("/api/purchase-request/999999");

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    /// <summary>
    /// Согласование менеджером: 204 и статус Approved.
    /// </summary>
    [Fact]
    public async Task Approve_AsManager_SetsApproved()
    {
        (int productId, decimal price) = await GetProductAsync("MON-DELL-24");
        int requestId = await CreateRequestAsync("employee.it@demo.local", (productId, 1, price));

        Authorize(await SignInAsync("manager.it@demo.local"));
        HttpResponseMessage approve = await Client.PostAsync($"/api/approval/{requestId}/approve", null);

        Assert.Equal(HttpStatusCode.NoContent, approve.StatusCode);

        HttpResponseMessage get = await Client.GetAsync($"/api/purchase-request/{requestId}");
        PurchaseRequestOutput output = (await get.Content.ReadFromJsonAsync<PurchaseRequestOutput>())!;

        Assert.Equal("Approved", output.Status);
        Assert.NotNull(output.DecidedBy);
    }

    /// <summary>
    /// Повторное решение: 400.
    /// </summary>
    [Fact]
    public async Task Approve_Twice_Returns400()
    {
        (int productId, decimal price) = await GetProductAsync("MON-DELL-24");
        int requestId = await CreateRequestAsync("employee.it@demo.local", (productId, 1, price));

        Authorize(await SignInAsync("manager.it@demo.local"));
        await Client.PostAsync($"/api/approval/{requestId}/approve", null);

        HttpResponseMessage second = await Client.PostAsync($"/api/approval/{requestId}/approve", null);

        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
    }

    /// <summary>
    /// Отклонение с комментарием: 204 и сохранённый комментарий.
    /// </summary>
    [Fact]
    public async Task Reject_WithComment_SetsRejectedAndComment()
    {
        (int productId, decimal price) = await GetProductAsync("MON-DELL-24");
        int requestId = await CreateRequestAsync("employee.it@demo.local", (productId, 1, price));

        Authorize(await SignInAsync("manager.it@demo.local"));
        HttpResponseMessage reject = await Client.PostAsJsonAsync($"/api/approval/{requestId}/reject",
            new { Comment = "нет бюджета" });

        Assert.Equal(HttpStatusCode.NoContent, reject.StatusCode);

        HttpResponseMessage get = await Client.GetAsync($"/api/purchase-request/{requestId}");
        PurchaseRequestOutput output = (await get.Content.ReadFromJsonAsync<PurchaseRequestOutput>())!;

        Assert.Equal("Rejected", output.Status);
        Assert.Equal("нет бюджета", output.DecisionComment);
    }

    /// <summary>
    /// Отклонение без комментария: 400.
    /// </summary>
    [Fact]
    public async Task Reject_WithoutComment_Returns400()
    {
        (int productId, decimal price) = await GetProductAsync("MON-DELL-24");
        int requestId = await CreateRequestAsync("employee.it@demo.local", (productId, 1, price));

        Authorize(await SignInAsync("manager.it@demo.local"));
        HttpResponseMessage reject = await Client.PostAsJsonAsync($"/api/approval/{requestId}/reject",
            new { Comment = "" });

        Assert.Equal(HttpStatusCode.BadRequest, reject.StatusCode);
    }

    /// <summary>
    /// Решение по заявке чужого отдела и решение сотрудником: 403.
    /// </summary>
    [Fact]
    public async Task Approve_CrossDepartmentOrEmployee_Returns403()
    {
        (int productId, decimal price) = await GetProductAsync("MON-DELL-24");
        int requestId = await CreateRequestAsync("employee.it@demo.local", (productId, 1, price));

        Authorize(await SignInAsync("manager.sales@demo.local"));
        HttpResponseMessage cross = await Client.PostAsync($"/api/approval/{requestId}/approve", null);

        Assert.Equal(HttpStatusCode.Forbidden, cross.StatusCode);

        Authorize(await SignInAsync("employee.it@demo.local"));
        HttpResponseMessage employee = await Client.PostAsync($"/api/approval/{requestId}/approve", null);

        Assert.Equal(HttpStatusCode.Forbidden, employee.StatusCode);
    }

    /// <summary>
    /// Удаление товара со ссылками в заявках: 409.
    /// </summary>
    [Fact]
    public async Task DeleteProduct_WithReferences_Returns409()
    {
        (int productId, decimal price) = await GetProductAsync("MON-DELL-24");
        await CreateRequestAsync("employee.it@demo.local", (productId, 1, price));

        Authorize(await SignInAsync("manager.it@demo.local"));
        HttpResponseMessage delete = await Client.DeleteAsync($"/api/product/{productId}");

        Assert.Equal(HttpStatusCode.Conflict, delete.StatusCode);
    }
}
