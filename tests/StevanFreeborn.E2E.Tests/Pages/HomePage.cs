using StevanFreeborn.E2E.Tests.Affordances;

namespace StevanFreeborn.E2E.Tests.Pages;

public static class HomePage
{
  public static INavigable Route => PageRoute.From("/");

  public static IPerceptible HeroImage => UiElement.From("img[src='/images/home-image.png']");
  public static IClickable PodcastDropdown => UiElement.From("a.dropdown-toggle:has-text('Podcast')");
  public static IPerceptible AfterBedtimeLink => UiElement.From("a.dropdown-item:has-text('After Bedtime')");
  public static IPerceptible DadSpeakLink => UiElement.From("a.dropdown-item:has-text('Dad Speak')");
  public static IReadable JoinCtaButton => UiElement.From("a.cta-button:has-text('JOIN!')");
}
