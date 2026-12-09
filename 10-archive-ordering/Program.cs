List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};

var result = artifacts
    .Where(x => x.Risk >= 30)
    .OrderBy(x => x.Name)
    .Select(x => $"{x.Name}: {x.Risk}");

foreach (var line in result)
{
    Console.WriteLine(line);
}

var newResult = artifacts
    .Where(x => x.Risk >= 50)
    .OrderBy(x => x.Risk)
    .Select(x => $"{x.Name}: {x.Risk}");

foreach (var line in newResult)
{
    Console.WriteLine(line);
}

// TODO: Where -> OrderBy -> Select.
// TODO: Lag også en egen OrderBy på Risk.
