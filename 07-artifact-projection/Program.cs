List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};

var Names = artifacts.Select(x => x.Name);
var RiskValues = artifacts.Select(x => x.Risk);
var FormattedStrings = artifacts.Select(x => $"{x.Name} ({x.Origin})");

foreach (var name in Names)
{
    Console.WriteLine(name);
}

foreach (var value in RiskValues)
{
    Console.WriteLine(value);
}

foreach (var name in FormattedStrings)
{
    Console.WriteLine(name);
}

// TODO: Bruk Select til tre ulike projeksjoner.