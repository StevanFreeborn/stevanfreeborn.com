using Microsoft.Playwright;
using StevanFreeborn.E2E.Tests.Affordances;
using StevanFreeborn.E2E.Tests.Assertions;
using StevanFreeborn.E2E.Tests.Assertions.Playwright;

namespace StevanFreeborn.E2E.Tests.Abilities.Playwright;

internal sealed class BrowseWithPlaywright : IBrowseTheWeb
{
  private readonly IPage _page;
  private readonly Uri _baseUri;
  private readonly List<string> _errors = [];

  private BrowseWithPlaywright(IPage page, Uri baseUri)
  {
    _page = page;
    _baseUri = baseUri;
    _page.PageError += (_, error) => _errors.Add(error);
  }

  public static BrowseWithPlaywright Using(IPage page, Uri baseUri)
  {
    return new(page, baseUri);
  }

  public async Task<int> NavigateToAsync(INavigable destination)
  {
    var response = await _page.GotoAsync(destination.Url);
    response.Should().NotBeNull();
    return response!.Status;
  }

  public Task ClickAsync(IClickable target)
  {
    return _page.ClickAsync(target.Selector);
  }

  public Task TypeAsync(ITypeable target, string text)
  {
    return _page.FillAsync(target.Selector, text);
  }

  public IElementAssertions Check(IPerceptible target)
  {
    var locator = _page.Locator(target.Selector);
    return PlaywrightElementAssertions.From(locator);
  }

  public Assertions.IPageAssertions CheckPage()
  {
    return PlaywrightPageAssertions.From(_page, _baseUri, _errors);
  }
}
