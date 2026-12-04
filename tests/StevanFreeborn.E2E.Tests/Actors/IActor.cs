using StevanFreeborn.E2E.Tests.Abilities;

namespace StevanFreeborn.E2E.Tests.Actors;

internal interface IActor
{
  Perform<TAbility> UsesAbility<TAbility>() where TAbility : IAbility;
}
