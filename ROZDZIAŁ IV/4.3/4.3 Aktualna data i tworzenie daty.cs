
        // 1. Bieżąca data i godzina
        DateTime teraz = DateTime.Now;
        Console.WriteLine($"Aktualna data i czas: {teraz}");

        // 2. Dzisiejsza data (godzina 00:00:00)
        DateTime dzisiaj = DateTime.Today;
        Console.WriteLine($"Dzisiaj (początek dnia): {dzisiaj}");

        // 3. Własna data (np. 1 stycznia 2027, godz. 12:00:00)
        DateTime nowyRok = new DateTime(2027, 1, 1, 12, 0, 0);
        Console.WriteLine($"Wybrana data: {nowyRok}");

