
class Figura
{
    private int bok = 4;

    public string Opisz()
    {
        return "To jest figura geometryczna.";
    }
}

class Kwadrat : Figura
{
    public override string Opisz()
    {
        return $"Kwadrat o boku {bok}.";
    }
}


