using StevanFreeborn.E2E.Tests.Affordances;

namespace StevanFreeborn.E2E.Tests.Pages;

public static class HomePage
{
  public static INavigable Route => PageRoute.From("/");

  public static IReadable Heading => UiElement.From("h1.site-title");
  public static IPerceptible Avatar => UiElement.From("img.avatar");
  public static IReadable JournalLink => UiElement.From("a.link-row[href='https://blog.stevanfreeborn.com/']");
  public static IReadable ResumeLink => UiElement.From("a.link-row[href='https://resume.stevanfreeborn.com/']");
  public static IReadable LinksPageLink => UiElement.From("a.link-row[href='https://links.stevanfreeborn.com/']");
  public static IReadable CodeLink => UiElement.From("footer a:has-text('Code')");
  public static IReadable EmailLink => UiElement.From("footer a:has-text('Email')");
}
