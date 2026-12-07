SpecimenVault vault = new SpecimenVault();

vault.Add("Glass Fern");
vault.Add("Blue Spore");
vault.Remove("Glass Fern");

vault.Add("Blood Type A");
vault.Add("Blood Type B");
vault.Add("Blood Type AB");
vault.Remove("Blood Type B");

vault.PrintAll();