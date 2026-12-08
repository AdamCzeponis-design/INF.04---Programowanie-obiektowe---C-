
        Dictionary<string, int> oceny = new Dictionary<string, int>();
        oceny["Adam"] = 5;
        oceny["Ola"] = 4;
        oceny.Add("Kasia", 3);

        Console.WriteLine($"Ocena Adama: {oceny["Adam"]}"); // wypisze 5
        Console.WriteLine($"Liczba wpisów: {oceny.Count}");

        oceny["Ola"] = 5; // aktualizacja istniejącego klucza
        oceny.Remove("Kasia"); // usuwa parę z kluczem "Kasia"

        Console.WriteLine($"Liczba wpisów po usunięciu: {oceny.Count}");
