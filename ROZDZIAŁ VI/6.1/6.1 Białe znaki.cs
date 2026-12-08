
using System.IO;
using System.Text;


string[] wiersze = File.ReadAllLines("klasa.txt", Encoding.UTF8);

foreach (string wiersz in wiersze)
{
    string czystyTekst = wiersz.Trim();

    if (!string.IsNullOrWhiteSpace(czystyTekst))
    {
        Console.WriteLine($"Uczeń: {czystyTekst}");
    }
}

