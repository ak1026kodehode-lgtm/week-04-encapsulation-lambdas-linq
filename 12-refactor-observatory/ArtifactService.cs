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
}