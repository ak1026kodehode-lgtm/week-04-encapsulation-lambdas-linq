ArtifactService artifacts = new ArtifactService();
artifacts.Add(new Artifact("Echo Stone", "Moon", 73));
artifacts.Add(new Artifact("Broken Compass", "Earth", 12));
artifacts.Add(new Artifact("Glass Seed", "Mars", 48));
artifacts.Add(new Artifact("Signal Cube", "Moon", 91));
artifacts.Add(new Artifact("Cold Lens", "Europa", 28));

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - Show all");
    Console.WriteLine("2 - Show high risk");
    Console.WriteLine("3 - Search origin");
    Console.WriteLine("4 - Quit");
    Console.Write("Choice: ");

    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        foreach (Artifact artifact in artifacts.GetAll())
        {
            Console.WriteLine($"{artifact.Name} | {artifact.Origin} | {artifact.Risk}");
        }
    }
    else if (choice == "2")
    {
        List<Artifact> highRisk = artifacts.GetAll()
            .Where(a => a.Risk >= 60)
            .ToList();

        foreach (Artifact artifact in highRisk)
        {
            Console.WriteLine($"{artifact.Name} | {artifact.Risk}");
        }
    }
    else if (choice == "3")
    {
        Console.Write("Origin: ");
        string? origin = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(origin))
        {
            List<Artifact> matches = artifacts.GetAll()
                .Where(a => a.Origin.Equals(origin, StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (Artifact artifact in matches)
            {
                Console.WriteLine(artifact.Name);
            }
        }
    }
    else if (choice == "4")
    {
        break;
    }
    else
    {
        Console.WriteLine("Unknown choice.");
    }
}

// TODO: Refaktorer den fungerende monolitten til tydelige ansvar/layers.
