List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};

var RiskAtLeast60 = artifacts.Where(x => x.Risk >= 60);
var IsMoon = artifacts.Where(x => x.Origin == "Moon");
var NameWithE = artifacts.Where(x => x.Name.Contains('E', StringComparison.OrdinalIgnoreCase));

foreach (var artifact in RiskAtLeast60)
{
    Console.WriteLine($"{artifact.Name} has Risk value at 60 or more.");
}

foreach (var artifact in IsMoon)
{
    Console.WriteLine($"{artifact.Name} is a moon.");
}

foreach (var artifact in NameWithE)
{
    Console.WriteLine($"{artifact.Name}'s name contains e/E.");
}

// TODO: Lag tre separate Where-queries.
