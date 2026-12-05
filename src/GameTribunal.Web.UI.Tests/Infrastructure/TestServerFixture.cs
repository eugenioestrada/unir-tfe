using AppClock = GameTribunal.Application.Contracts.IClock;
using GameTribunal.Web.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GameTribunal.Web.UI.Tests.Infrastructure;

/// <summary>
/// Starts the real application on loopback with Kestrel and a controllable activity clock.
/// </summary>
public sealed class TestServerFixture : IAsyncLifetime
{
    public const string CollectionName = "Playwright UI Tests";
    private readonly TestClock _clock = new();
    private WebApplicationFactory<App>? _factory;
    private HttpClient? _client;

    public Uri BaseAddress => _client?.BaseAddress ?? throw new InvalidOperationException("Test server is not running.");

    public Task InitializeAsync()
    {
        _factory = new GameApplicationFactory(_clock);
        _factory.UseKestrel(0);
        _client = _factory.CreateClient();
        return Task.CompletedTask;
    }

    /// <summary>
    /// Advances application time without changing production thresholds or the monitor's polling interval.
    /// </summary>
    public void AdvanceTime(TimeSpan amount) => _clock.Advance(amount);

    public async Task DisposeAsync()
    {
        _client?.Dispose();
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }
    }

    private sealed class GameApplicationFactory(TestClock clock) : WebApplicationFactory<App>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services =>
                services.Replace(ServiceDescriptor.Singleton<AppClock>(clock)));
        }
    }

    private sealed class TestClock : AppClock
    {
        private readonly DateTime _start = DateTime.UtcNow;
        private long _offsetTicks;

        public DateTime UtcNow => _start.AddTicks(Interlocked.Read(ref _offsetTicks));

        public void Advance(TimeSpan amount) => Interlocked.Add(ref _offsetTicks, amount.Ticks);
    }
}

[CollectionDefinition(TestServerFixture.CollectionName)]
public sealed class PlaywrightCollection : ICollectionFixture<TestServerFixture>
{
}