
using System.IO;
using System.Text;

        Console.Write("Wpisz notatkę: ");
        string wpis = Console.ReadLine();

        File.WriteAllText("notatki.txt", wpis + "\n", Encoding.UTF8);

