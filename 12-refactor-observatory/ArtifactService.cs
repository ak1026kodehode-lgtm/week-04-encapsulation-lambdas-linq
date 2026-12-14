public class ArtifactService
{
    private List<Artifact> artifacts = new List<Artifact>();

    public void Add(Artifact artifact)
    {
        artifacts.Add(artifact);
    }

    public List<Artifact> GetAll()
    {
        return artifacts.ToList();
    }

    public List<Artifact> GetHighRisk(int minRisk = 60)
    {
        return artifacts
            .Where(a => a.Risk >= minRisk)
            .ToList();
    }

    public List<Artifact> FindByOrigin(string origin)
    {
        return artifacts
            .Where(a => a.Origin.Equals(origin, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}