Programista p = new Programista("Tomek", "C#");
p.PrzedstawSie();
class Pracownik
{
    public string imie;

    public Pracownik(string imie)
    {
        this.imie = imie;
    }

    public virtual void PrzedstawSie()
    {
        Console.WriteLine($"Jestem pracownikiem i nazywam się {imie}.");
    }
}

class Programista : Pracownik
{
    public string glownyJezyk;

    public Programista(string imie, string glownyJezyk) : base(imie)
    {
        this.glownyJezyk = glownyJezyk;
    }

    public override void PrzedstawSie()
    {
        Console.WriteLine($"Jestem programistą {imie}, piszę w {glownyJezyk}.");
    }
}

      
