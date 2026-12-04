namespace StevanFreeborn.E2E.Tests.Assertions;

internal interface IElementAssertions
{
  Task IsVisibleAsync();
  Task HasAttributeAsync(string name, string expectedValue);
  Task IsLoadedImageAsync();
}
