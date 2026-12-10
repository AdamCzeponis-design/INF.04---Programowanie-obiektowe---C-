Ksiazka ksiazka1 = new Ksiazka(); // wywołuje konstruktor bezparametrowy
ksiazka1.WypiszInfo();
class Ksiazka
{
    public string tytul;
    public int strony;

    // Konstruktor bezparametrowy
    public Ksiazka()
    {
        tytul = "Brak tytułu";
        strony = 100;
    }

    public void WypiszInfo()
    {
        Console.WriteLine($"Tytuł: {tytul}, liczba stron: {strony}");
    }
}



        
