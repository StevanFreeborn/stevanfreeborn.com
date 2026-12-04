using Microsoft.Playwright;
using StevanFreeborn.E2E.Tests.Affordances;

namespace StevanFreeborn.E2E.Tests.Assertions.Playwright;

internal sealed class PlaywrightPageAssertions : IPageAssertions
{
  private readonly IPage _page;
  private readonly Uri _baseUri;
  private readonly IReadOnlyList<string> _errors;

  private PlaywrightPageAssertions(IPage page, Uri baseUri, IReadOnlyList<string> errors)
  {
    _page = page;
    _baseUri = baseUri;
    _errors = errors;
  }

  public static PlaywrightPageAssertions From(IPage page, Uri baseUri, IReadOnlyList<string> errors)
  {
    return new(page, baseUri, errors);
  }

  public async Task HasTitleAsync(string expectedTitle)
  {
    var title = await _page.TitleAsync();
    title.Should().Be(expectedTitle);
  }

  public async Task HasUrlAsync(INavigable expectedDestination)
  {
    var expectedUri = new Uri(_baseUri, expectedDestination.Url).ToString();
    await _page.WaitForURLAsync(expectedUri);
  }

  public void HasNoErrors()
  {
    _errors.Should().BeEmpty();
  }
}
