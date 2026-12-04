using StevanFreeborn.E2E.Tests.Affordances;

namespace StevanFreeborn.E2E.Tests.Assertions;

internal interface IPageAssertions
{
  Task HasTitleAsync(string expectedTitle);
  Task HasUrlAsync(INavigable expectedDestination);
  void HasNoErrors();
}
