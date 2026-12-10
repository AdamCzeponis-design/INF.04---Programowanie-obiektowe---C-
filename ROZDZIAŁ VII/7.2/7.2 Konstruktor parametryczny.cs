Samochod auto1 = new Samochod("Toyota", 2020);
Samochod auto2 = new Samochod("Skoda", 2023);

auto1.PokazDane();
auto2.PokazDane();
class Samochod
{
    public string marka;
    public int rokProdukcji;

    // Konstruktor parametryczny
    public Samochod(string marka, int rokProdukcji)
    {
        this.marka = marka;
        this.rokProdukcji = rokProdukcji;
    }

    public void PokazDane()
    {
        Console.WriteLine($"{marka} ({rokProdukcji})");
    }
}

       
