using StevanFreeborn.E2E.Tests.Affordances;
using StevanFreeborn.E2E.Tests.Assertions;

namespace StevanFreeborn.E2E.Tests.Abilities;

internal interface IBrowseTheWeb : IAbility
{
  Task<int> NavigateToAsync(INavigable destination);
  Task ClickAsync(IClickable target);
  Task TypeAsync(ITypeable target, string text);
  IElementAssertions Check(IPerceptible target);
  IPageAssertions CheckPage();
}
