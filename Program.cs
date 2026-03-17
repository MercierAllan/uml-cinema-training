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

        Movie m2 = new Movie("Inception", 2.8, d1);
        Console.WriteLine("Le nom du film est : " + m2.GetTitle());
        Console.WriteLine("La durée du film est : " + m2.GetDuration() + " heures");

        Director d2 = new Director("Lola", "Smith");
        Console.WriteLine("Le nom du réalisateur est : " + d2.GetFirstName() + " " + d2.GetLastName());

        Playlist p1 = new Playlist("Mes films préférés");
        p1.AddMovie(m1);
        p1.AddMovie(m2);
        Console.WriteLine("Les films de la playlist sont : ");
        foreach (Movie m in p1.GetMovies())
        {
            Console.WriteLine("- " + m.GetTitle());
        }   
    }
}

