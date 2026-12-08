
        List<string> imiona = new List<string>();
        imiona.Add("Adam");
        imiona.Add("Ola");
        imiona.Insert(1, "Kamil"); // wstawia "Kamil" na indeks 1

        string[] dodatkowe = { "Ola", "Tomek" };
        imiona.AddRange(dodatkowe);

        Console.WriteLine($"Element na indeksie 1: {imiona[1]}"); // wypisze "Kamil"
        Console.WriteLine($"Liczba elementów: {imiona.Count}");

        imiona.Remove("Ola");   // usuwa pierwsze wystąpienie "Ola"
        imiona.RemoveAt(0);     // usuwa element na indeksie 0

        Console.WriteLine($"Liczba elementów po usunięciu: {imiona.Count}");


