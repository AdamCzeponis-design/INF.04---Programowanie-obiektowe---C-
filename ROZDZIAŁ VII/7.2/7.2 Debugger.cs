
Produkt p1 = new Produkt();
Console.WriteLine(p1.nazwa);
class Produkt
{
    public string nazwa;
    public int cena;

    public Produkt(string nazwa, int cena)
    {
        this.nazwa = nazwa;
        this.cena = cena;
    }
}


