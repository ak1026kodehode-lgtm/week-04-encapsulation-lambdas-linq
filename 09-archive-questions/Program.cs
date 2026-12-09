List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};

var VeryHighRisk = artifacts.Any(x => x.Risk >= 90);

if (VeryHighRisk)
{
    Console.WriteLine("1 or multiple items is a very high risk");
}
else
{
    Console.WriteLine("No items are very high risk");
}

var CountMars = artifacts.Count(x => x.Origin == "Mars");

Console.WriteLine($"Mars is used {CountMars} times");

var CountArtifacts = artifacts.Count();

Console.WriteLine($"There are a total of {CountArtifacts} artifacts");

var MarsExist = artifacts.Any(x => x.Origin == "Mars");

if (MarsExist)
{
    Console.WriteLine("Mars exists");
}
else
{
    Console.WriteLine("Mars doesn't exist");
}

// TODO: Bruk Any og Count til å svare på spørsmålene.
