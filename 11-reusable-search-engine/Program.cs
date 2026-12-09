ArtifactArchive archive = new ArtifactArchive();
archive.Add(new Artifact("Echo Stone", "Moon", 73));
archive.Add(new Artifact("Broken Compass", "Earth", 12));
archive.Add(new Artifact("Glass Seed", "Mars", 48));
archive.Add(new Artifact("Signal Cube", "Moon", 91));

// TODO: Kall FindArtifacts med minst tre forskjellige lambdas. 

var HighRisk = archive.FindArtifacts(x => x.Risk >= 60 && x.Origin == "Moon");
var MoonOrigin = archive.FindArtifacts(x => x.Origin == "Moon");
var ContainsStone = archive.FindArtifacts(x => x.Name.Contains("Stone"));

var combined = HighRisk
    .Intersect(MoonOrigin)
    .Intersect(ContainsStone);

if (HighRisk.Count > 0 && MoonOrigin.Count > 0 && ContainsStone.Count > 0)
{
    foreach (var item in combined)
    {
        Console.WriteLine(item);
    }
}