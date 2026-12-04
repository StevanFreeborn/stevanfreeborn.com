using StevanFreeborn.E2E.Tests.Affordances;

namespace StevanFreeborn.E2E.Tests.Pages;

public static class NotFoundPage
{
  public static INavigable Route => PageRoute.From("/non-existent-page");

  public static IPerceptible SadMac => UiElement.From(".sad-mac");
  public static IClickable GoHomeLink => UiElement.From("a.home-link:has-text('Go to home page.')");
}
