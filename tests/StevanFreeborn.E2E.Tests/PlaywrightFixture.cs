using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Playwright;

namespace StevanFreeborn.E2E.Tests;

public sealed class PlaywrightFixture : IAsyncLifetime
{
  private WebApplicationFactory<Program>? _factory;
  private IPlaywright? _playwright;

  public IBrowser Browser { get; private set; } = null!;
  public Uri BaseUri { get; private set; } = null!;

  public async ValueTask InitializeAsync()
  {
    _factory = new WebApplicationFactory<Program>();
    _factory.UseKestrel(0);
    _factory.StartServer();

    BaseUri = _factory.ClientOptions.BaseAddress;

    _playwright = await Playwright.CreateAsync();

    Browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
    {
      Headless = true,
    });
  }

  public async ValueTask DisposeAsync()
  {
    if (Browser is not null)
    {
      await Browser.DisposeAsync();
    }

    _playwright?.Dispose();

    if (_factory is not null)
    {
      await _factory.DisposeAsync();
    }
  }
}