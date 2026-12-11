namespace StevanFreeborn.Web.Tests;

public sealed class StaticAssetManifestTests
{
  [Fact]
  public void Create_ReturnsStableNonEmptyVersion()
  {
    var first = StaticAssetManifest.Create(typeof(Program).Assembly).Version;
    var second = StaticAssetManifest.Create(typeof(Program).Assembly).Version;

    first.Should().Be(second);
    first.Should().HaveLength(8);
    first.Should().NotBe("e3b0c442", "the SHA-256 of no input means no embedded assets were hashed");
  }
}
