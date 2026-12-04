using StevanFreeborn.E2E.Tests.Abilities;
using StevanFreeborn.E2E.Tests.Abilities.Playwright;
using StevanFreeborn.E2E.Tests.Actors;
using StevanFreeborn.E2E.Tests.Pages;

namespace StevanFreeborn.E2E.Tests;

public sealed class SiteE2ETests(PlaywrightFixture fixture) : EndToEndTest(fixture)
{
  [Fact]
  public async Task GivenAUser_WhenTheyVisitTheHomePage_ThenTheySeeExpectedContentAndLinks()
  {
    var user = TestUser.WhoCan(BrowseWithPlaywright.Using(Page, BaseUri));

    var status = await user.UsesAbility<IBrowseTheWeb>().To().NavigateToAsync(HomePage.Route);
    status.Should().Be(200);

    await user.UsesAbility<IBrowseTheWeb>().To().CheckPage().HasTitleAsync("Stevan Freeborn | Software Engineer, Husband, & Dad");
    await user.UsesAbility<IBrowseTheWeb>().To().Check(HomePage.Heading).IsVisibleAsync();
    await user.UsesAbility<IBrowseTheWeb>().To().Check(HomePage.Avatar).IsLoadedImageAsync();

    await user.UsesAbility<IBrowseTheWeb>().To().Check(HomePage.JournalLink).IsVisibleAsync();
    await user.UsesAbility<IBrowseTheWeb>().To().Check(HomePage.ResumeLink).IsVisibleAsync();
    await user.UsesAbility<IBrowseTheWeb>().To().Check(HomePage.LinksPageLink).IsVisibleAsync();

    await user.UsesAbility<IBrowseTheWeb>().To().Check(HomePage.CodeLink).IsVisibleAsync();
    await user.UsesAbility<IBrowseTheWeb>().To().Check(HomePage.EmailLink).IsVisibleAsync();

    user.UsesAbility<IBrowseTheWeb>().To().CheckPage().HasNoErrors();
  }

  [Fact]
  public async Task GivenAUser_WhenTheyVisitAnUnknownRoute_ThenTheySeeSadMacAndCanNavigateHome()
  {
    var user = TestUser.WhoCan(BrowseWithPlaywright.Using(Page, BaseUri));

    var status = await user.UsesAbility<IBrowseTheWeb>().To().NavigateToAsync(NotFoundPage.Route);
    status.Should().Be(404);

    await user.UsesAbility<IBrowseTheWeb>().To().Check(NotFoundPage.SadMac).IsVisibleAsync();

    await user.UsesAbility<IBrowseTheWeb>().To().ClickAsync(NotFoundPage.GoHomeLink);
    await user.UsesAbility<IBrowseTheWeb>().To().CheckPage().HasUrlAsync(HomePage.Route);
  }
}
