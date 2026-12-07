using System.Security.Cryptography.X509Certificates;

public class Archive
{
    private List<string> entries = new List<string>();

    public int Count => entries.Count;

    public void Add(string entry)
    {
        entries.Add(entry);
    }

    public List<string> GetEntries()
    {
        // DESIGNFEIL med vilje: denne lekker den interne listen.
        entries.Clear();

        List<string> newEntries = new List<string>();
        {
            newEntries.Add("Ring");
            newEntries.Add("Ring");
            newEntries.Add("Ring");
            newEntries.Add("Ring");
            newEntries.Add("Ring");
            newEntries.Add("Ring");
            newEntries.Add("Ring");
            newEntries.Add("Bananaphone");
        }

        return newEntries;
    }
}
