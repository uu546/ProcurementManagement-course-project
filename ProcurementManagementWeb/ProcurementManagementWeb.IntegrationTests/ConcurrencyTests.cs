using ProcurementManagementWeb.IntegrationTests.Infrastructure;
using System.Net;

namespace ProcurementManagementWeb.IntegrationTests;

/// <summary>
/// Интеграционный тест конкурентного согласования.
/// </summary>
public class ConcurrencyTests : IntegrationTestBase
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="fixture">Фикстура коллекции.</param>
    public ConcurrencyTests(ApiFixture fixture) : base(fixture)
    {
    }

    /// <summary>
    /// Параллельные approve и reject: ровно один 204, второй 409,
    /// а в БД сохраняется решение победившего запроса.
    /// </summary>
    [Fact]
    public async Task ConcurrentDecisions_ExactlyOneSucceeds()
    {
        (int productId, decimal price) = await GetProductAsync("MON-DELL-24");

        int requestId = await CreateRequestAsync("employee.it@demo.local", (productId, 1, price));

        Authorize(await SignInAsync("manager.it@demo.local"));

        Task<HttpResponseMessage> approve = Client.PostAsync($"/api/approval/{requestId}/approve", null);
        Task<HttpResponseMessage> reject = Client.PostAsJsonAsync($"/api/approval/{requestId}/reject",
            new { Comment = "параллельное отклонение" });

        HttpResponseMessage[] responses = await Task.WhenAll(approve, reject);
        HttpStatusCode[] statuses = responses.Select(r => r.StatusCode).ToArray();

        Assert.Equal(1, statuses.Count(s => s == HttpStatusCode.NoContent));
        Assert.Contains(statuses, s => s is HttpStatusCode.Conflict or HttpStatusCode.BadRequest);

        string expectedStatus = statuses[0] == HttpStatusCode.NoContent
            ? "Approved"
            : "Rejected";

        string actualStatus = await GetRequestAsync(requestId);

        Assert.Equal(expectedStatus, actualStatus);
    }
}
