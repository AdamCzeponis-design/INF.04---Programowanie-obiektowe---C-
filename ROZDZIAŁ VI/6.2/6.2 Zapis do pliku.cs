
using System.IO;
using System.Text;

// Zapisuje tekst (jeśli plik istniał, nadpisuje jego zawartość)
File.WriteAllText("dziennik.txt", "Start programu\n", Encoding.UTF8);

// Dopisuje kolejny wpis na końcu pliku
File.AppendAllText("dziennik.txt", "Użytkownik zalogował się\n", Encoding.UTF8);

Console.WriteLine("Zapisano dane do pliku dziennik.txt");


