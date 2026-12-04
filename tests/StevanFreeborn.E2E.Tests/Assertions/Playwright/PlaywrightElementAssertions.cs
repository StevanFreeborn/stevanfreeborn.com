using Microsoft.Playwright;

namespace StevanFreeborn.E2E.Tests.Assertions.Playwright;

internal sealed class PlaywrightElementAssertions : IElementAssertions
{
  private readonly ILocator _locator;

  private PlaywrightElementAssertions(ILocator locator)
  {
    _locator = locator;
  }

  public static PlaywrightElementAssertions From(ILocator locator)
  {
    return new(locator);
  }

  public async Task IsVisibleAsync()
  {
    var isVisible = await _locator.IsVisibleAsync();
    isVisible.Should().BeTrue();
  }

  public async Task HasAttributeAsync(string name, string expectedValue)
  {
    var actualValue = await _locator.GetAttributeAsync(name);
    actualValue.Should().Be(expectedValue);
  }

  public async Task IsLoadedImageAsync()
  {
    var isLoaded = await _locator.EvaluateAsync<bool>(
      "img => Boolean(img && img.complete && img.naturalWidth > 0)"
    );
    isLoaded.Should().BeTrue();
  }
}
