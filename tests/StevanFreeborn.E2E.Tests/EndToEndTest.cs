using Microsoft.Playwright;

namespace StevanFreeborn.E2E.Tests;

public abstract class EndToEndTest(PlaywrightFixture fixture) : IClassFixture<PlaywrightFixture>, IAsyncLifetime
{
  private IBrowserContext? _context;

  protected IPage Page { get; private set; } = null!;
  protected Uri BaseUri => fixture.BaseUri;

  public async ValueTask InitializeAsync()
  {
    _context = await fixture.Browser.NewContextAsync(new BrowserNewContextOptions
    {
      BaseURL = fixture.BaseUri.ToString(),
    });

    Page = await _context.NewPageAsync();
  }

  public async ValueTask DisposeAsync()
  {
    if (Page is not null)
    {
      await Page.CloseAsync();
    }

    if (_context is not null)
    {
      await _context.DisposeAsync();
    }

    GC.SuppressFinalize(this);
  }
}