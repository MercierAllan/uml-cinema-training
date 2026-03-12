using System.Reflection.Metadata;

namespace uml_cinema_training;

class Program
{
    static void Main(string[] args)
    {
        Movie m1 = new Movie("The Matrix", 2.5);
        Console.WriteLine("Le nom du film est : " + m1.GetTitle());
        Console.WriteLine("La durée du film est : " + m1.GetDuration() + " heures");

        Director d1 = new Director("Lana", "Wachowski", "USA");
        Console.WriteLine("Le nom du réalisateur est : " + d1.GetFirstName() + " " + d1.GetLastName());
        Console.WriteLine("Le pays du réalisateur est : " + d1.GetCountry());
    }
}

