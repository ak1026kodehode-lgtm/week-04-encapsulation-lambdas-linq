Archive archive = new Archive();
archive.Add("A-1");
archive.Add("A-2");
archive.Add("A-3");

List<string> outsideList = archive.GetEntries();

outsideList.Clear();

outsideList.Add("B-5");
outsideList.Add("B-5");


// TODO del A: Clear outsideList og observer archive.Count.
// TODO del B: Fiks GetEntries(), og prøv eksperimentet på nytt.

Console.WriteLine($"Archive count: {archive.Count}");
