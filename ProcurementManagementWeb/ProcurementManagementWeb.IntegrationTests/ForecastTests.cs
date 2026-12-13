using System.Net;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.IntegrationTests.Infrastructure;

namespace ProcurementManagementWeb.IntegrationTests;

/// <summary>
/// Интеграционные тесты ML-прогноза.
/// </summary>
public class ForecastTests : IntegrationTestBase
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="fixture">Фикстура коллекции.</param>
    public ForecastTests(ApiFixture fixture) : base(fixture)
    {
    }

    /// <summary>
    /// Прогноз при отсутствии истории: 400; при наличии: 200 с историей и стоимостью.
    /// </summary>
    [Fact]
    public async Task Forecast_InsufficientHistory400_SufficientHistory200()
    {
        (int sofaId, decimal sofaPrice) = await GetProductAsync("SOFA");

        Authorize(await SignInAsync("employee.it@demo.local"));
        HttpResponseMessage insufficient = await Client.GetAsync($"/api/forecast/{sofaId}");

        Assert.Equal(HttpStatusCode.BadRequest, insufficient.StatusCode);

        Authorize(await SignInAsync("employee.sales@demo.local"));
        HttpResponseMessage ok = await Client.GetAsync($"/api/forecast/{sofaId}");

        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);

        ForecastOutput output = (await ok.Content.ReadFromJsonAsync<ForecastOutput>())!;

        Assert.Equal(24, output.History.Count);
        Assert.Equal(output.ForecastQuantity * sofaPrice, output.EstimatedCost);
        Assert.Equal(DateTime.UtcNow.AddMonths(1).Month, output.ForecastMonth);
    }
}
