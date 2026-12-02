
using System.IO;
using System.Text;


string[] przedmioty = { "Matematyka", "Informatyka", "Język polski", "Fizyka" };

File.WriteAllLines("przedmioty.txt", przedmioty, Encoding.UTF8);

Console.WriteLine("Lista przedmiotów została zapisana.");



