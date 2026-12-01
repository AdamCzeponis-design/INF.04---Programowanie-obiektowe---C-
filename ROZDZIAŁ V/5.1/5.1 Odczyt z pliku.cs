using System.IO;
using System.Text;

// Wczytujemy cały plik jako jeden tekst
string calyTekst = File.ReadAllText("notatka.txt", Encoding.UTF8);
Console.WriteLine("Treść notatki:");
Console.WriteLine(calyTekst);

// Wczytujemy plik linia po linii do tablicy
string[] zadania = File.ReadAllLines("zadania.txt", Encoding.UTF8);
foreach (string zadanie in zadania)
{
    Console.WriteLine($"- {zadanie}");
}



