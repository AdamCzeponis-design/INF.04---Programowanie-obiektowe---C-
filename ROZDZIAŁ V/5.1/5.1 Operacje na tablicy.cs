
        int[] oceny = { 4, 2, 5, 2, 3 };

        Array.Sort(oceny); // rosnąco: 2, 2, 3, 4, 5
        Console.WriteLine($"Pierwsza dwójka na indeksie: {Array.IndexOf(oceny, 2)}");
        Console.WriteLine($"Ostatnia dwójka na indeksie: {Array.LastIndexOf(oceny, 2)}");

        bool czyJestPiatka = Array.Exists(oceny, x => x == 5);
        int pierwszaPowyzejTrzech = Array.Find(oceny, x => x > 3);
        int[] dobreOceny = Array.FindAll(oceny, x => x >= 4);

        Console.WriteLine($"Czy jest piątka: {czyJestPiatka}");
        Console.WriteLine($"Pierwsza ocena > 3: {pierwszaPowyzejTrzech}");
        Console.WriteLine($"Liczba ocen >= 4: {dobreOceny.Length}");

        Array.Reverse(oceny); // odwracamy kolejność

        int[] kopia = new int[3];
        Array.Copy(oceny, kopia, 3); // kopiujemy 3 pierwsze elementy do tablicy kopia
        Console.WriteLine($"Pierwszy element kopii: {kopia[0]}");

