
        Dictionary<string, int> ceny = new Dictionary<string, int>
        {
            { "Chleb", 5 },
            { "Mleko", 4 },
            { "Masło", 8 }
        };

        if (ceny.ContainsKey("Chleb"))
        {
            Console.WriteLine($"Cena chleba: {ceny["Chleb"]} zł");
        }

        Console.WriteLine($"Czy jest produkt za 8 zł? {ceny.ContainsValue(8)}");

        Console.WriteLine("Wszystkie klucze:");
        foreach (string produkt in ceny.Keys)
        {
            Console.WriteLine($"- {produkt}");
        }

        Console.WriteLine("Wszystkie wartości:");
        foreach (int cena in ceny.Values)
        {
            Console.WriteLine($"- {cena} zł");
        }


