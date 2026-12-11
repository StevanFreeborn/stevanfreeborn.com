using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

namespace StevanFreeborn.Web.Tests;

public sealed class WebEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
  private readonly HttpClient _client;

  public WebEndpointsTests(WebApplicationFactory<Program> factory)
  {
    ArgumentNullException.ThrowIfNull(factory);

    _client = factory.CreateClient(new WebApplicationFactoryClientOptions
    {
      AllowAutoRedirect = false,
    });
  }

  [Fact]
  public async Task GetHome_ReturnsSuccessAndExpectedContent()
  {
    var ct = TestContext.Current.CancellationToken;
    var response = await _client.GetAsync("/", ct);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    response.Content.Headers.ContentType?.MediaType.Should().Be("text/html");

    var html = await response.Content.ReadAsStringAsync(ct);
    html.Should().Contain("<title>Stevan Freeborn | Software Engineer, Husband, &amp; Dad</title>");
    html.Should().Contain("http://localhost/og-image.png");
    html.Should().Contain("/index.css?v=");
    html.Should().Contain("stevan freeborn");
    html.Should().Contain("Hi, I’m Stevan.");
    html.Should().Contain("https://github.com/StevanFreeborn.png");
    html.Should().Contain("https://blog.stevanfreeborn.com/");
    html.Should().Contain("https://resume.stevanfreeborn.com/");
    html.Should().Contain("https://links.stevanfreeborn.com/");
    html.Should().Contain("https://github.com/StevanFreeborn/stevanfreeborn.com");
  }

  [Fact]
  public async Task GetUnknownRoute_ReturnsNotFoundWithSadMacPage()
  {
    var ct = TestContext.Current.CancellationToken;
    var response = await _client.GetAsync("/does-not-exist", ct);

    response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    response.Content.Headers.ContentType?.MediaType.Should().Be("text/html");

    var html = await response.Content.ReadAsStringAsync(ct);
    html.Should().Contain("sad-mac");
    html.Should().Contain("Error 404: Not Found");
    html.Should().Contain("Go to home page.");
  }

  [Fact]
  public async Task GetVersionedStaticAsset_ReturnsImmutableCacheControl()
  {
    var response = await _client.GetAsync("/index.css?v=test", TestContext.Current.CancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    response.Headers.CacheControl?.Public.Should().BeTrue();
    response.Headers.CacheControl?.MaxAge.Should().Be(TimeSpan.FromDays(365));
    response.Headers.CacheControl?.Extensions.Should().Contain(extension => extension.Name == "immutable");
  }

  [Fact]
  public async Task GetUnversionedStaticAsset_ReturnsNoCache()
  {
    var response = await _client.GetAsync("/index.css", TestContext.Current.CancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    response.Headers.CacheControl?.NoCache.Should().BeTrue();
  }

  [Fact]
  public async Task GetHealth_ReturnsHealthy()
  {
    var ct = TestContext.Current.CancellationToken;
    var response = await _client.GetAsync("/health", ct);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    var body = await response.Content.ReadAsStringAsync(ct);
    body.Should().Contain("healthy");
  }

  [Theory]
  [InlineData("/index.css", "text/css")]
  [InlineData("/404.css", "text/css")]
  [InlineData("/favicon.ico", "image/x-icon")]
  [InlineData("/fonts/CaskaydiaCoveNFM-Regular.woff2", "font/woff2")]
  [InlineData("/og-image.png", "image/png")]
  public async Task GetEmbeddedStaticAsset_ReturnsSuccessAndExpectedContentType(string path, string expectedMediaType)
  {
    var response = await _client.GetAsync(path, TestContext.Current.CancellationToken);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    response.Content.Headers.ContentType?.MediaType.Should().Be(expectedMediaType);
  }
}