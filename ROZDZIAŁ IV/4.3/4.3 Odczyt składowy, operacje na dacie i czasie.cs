
        DateTime teraz = DateTime.Now;

        // Odczyt składowych
        Console.WriteLine($"Rok: {teraz.Year}, Miesiąc: {teraz.Month}, Dzień: {teraz.Day}");
        Console.WriteLine($"Dzień tygodnia: {teraz.DayOfWeek}");

        // Dodawanie dni i godzin
        DateTime zaTydzien = teraz.AddDays(7);
        DateTime dwieGodzinyTemu = teraz.AddHours(-2);
        Console.WriteLine($"Za 7 dni: {zaTydzien:yyyy-MM-dd HH:mm}");
        Console.WriteLine($"2 godziny temu: {dwieGodzinyTemu:HH:mm}");

        // Różnica między dwiema datami -> TimeSpan
        DateTime egzamin = new DateTime(2026, 12, 15);
        TimeSpan pozostalo = egzamin - teraz.Date;
        Console.WriteLine($"Do egzaminu pozostało dni: {pozostalo.Days}");


