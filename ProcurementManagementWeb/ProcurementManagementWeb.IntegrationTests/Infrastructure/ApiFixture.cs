using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace ProcurementManagementWeb.IntegrationTests.Infrastructure;

/// <summary>
/// Фикстура: один PostgreSQL-контейнер и одна фабрика API на тестовую коллекцию.
/// </summary>
public class ApiFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder()
       .WithImage("postgres:17-alpine")
       .Build();

    /// <summary>
    /// Фабрика тестируемого API.
    /// </summary>
    public WebApplicationFactory<Program> Factory { get; private set; } = null!;

    /// <summary>
    /// Метод поднимает контейнер и фабрику (миграции и seed применяются при старте API).
    /// </summary>
    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        Factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:DefaultConnection", _container.GetConnectionString());
        });

        using HttpClient client = Factory.CreateClient();
    }

    /// <summary>
    /// Метод останавливает фабрику и контейнер после коллекции.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        await Factory.DisposeAsync();
        await _container.DisposeAsync();
    }
}

/// <summary>
/// Тестовая коллекция с общей фикстурой.
/// </summary>
[CollectionDefinition("Integration")]
public class IntegrationCollection : ICollectionFixture<ApiFixture>
{
}