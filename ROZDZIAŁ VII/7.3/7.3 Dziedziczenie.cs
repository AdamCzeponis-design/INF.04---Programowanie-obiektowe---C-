Pies reksio = new Pies();
reksio.imie = "Reksio";
reksio.Jedz();
reksio.Szczekaj();
class Zwierze
{
    public string imie;
    protected int energia = 100;

    public void Jedz()
    {
        Console.WriteLine($"{imie} je posiłek.");
    }
}

class Pies : Zwierze
{
    public void Szczekaj()
    {
        Console.WriteLine($"{imie} szczeka: Hau! Hau! (energia: {energia})");
    }
}

  
