
        List<int> punkty = new List<int> { 15, 4, 25, 15, 8, 30 };

        Console.WriteLine($"Czy zawiera 25? {punkty.Contains(25)}");
        Console.WriteLine($"Pierwszy indeks 15: {punkty.IndexOf(15)}");
        Console.WriteLine($"Ostatni indeks 15: {punkty.LastIndexOf(15)}");

        bool czyJestWiekszeNiz20 = punkty.Exists(x => x > 20);
        int pierwszyWyzszyNiz10 = punkty.Find(x => x > 10);
        List<int> wysokieWyniki = punkty.FindAll(x => x >= 15);

        Console.WriteLine($"Czy jest > 20: {czyJestWiekszeNiz20}");
        Console.WriteLine($"Pierwszy > 10: {pierwszyWyzszyNiz10}");
        Console.WriteLine($"Ile wysokich wyników (>= 15): {wysokieWyniki.Count}");

        punkty.RemoveAll(x => x < 10); // usuwa liczby mniejsze niż 10
        punkty.Sort();                  // sortuje rosnąco
        punkty.Reverse();               // odwraca kolejność

        Console.WriteLine($"Pierwszy element po Sort i Reverse: {punkty[0]}");


