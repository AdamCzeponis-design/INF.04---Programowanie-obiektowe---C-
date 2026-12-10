
class Uczen
{
    private string hasloSzkolne = "tajne123"; // widoczne tylko wewnątrz klasy Uczen
    protected int punktyZachowania = 100;   // widoczne tu i w klasach dziedziczących
    internal string klasaSzkolna = "2A";    // widoczne w tym samym projekcie

    public void PokazKlase()
    {
        Console.WriteLine($"Klasa: {klasaSzkolna}");
    }

    private bool SprawdzHaslo(string wpisane)
    {
        return wpisane == hasloSzkolne;
    }
}


