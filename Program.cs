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

        Studio s1 = new Studio("Warner Bros", "Los Angeles");
        Movie m3 = new Movie("The Dark Knight", 2.3, s1);
        Movie m4 = new Movie("The Dark Knight Rises", 2.4, s1);
        Playlist p2 = new Playlist("Films de super-héros");
        p2.AddMovie(m3);
        p2.AddMovie(m4);
        Console.WriteLine("Le nom des studios par film de la playlist sont : ");
        foreach (Movie m in p2.GetMovies())
        {
            Console.WriteLine("- " + m.GetTitle() + " : " + s1.GetName() + " à " + s1.GetCity());
        }

        Series sr1 = new Series("Game of Thrones", 12, 8);
        Console.WriteLine("Le nom de la série est : " + sr1.GetTitle());
        Console.WriteLine("Le nombre de saisons de la série est : " + sr1.GetSeasonCount());
        Console.WriteLine("Le nombre d'épisodes par saison de la série est : " + sr1.GetDuration());

        Viewer v1 = new Viewer("Alice", "Hughes", "alice.hughes@example.com");
        Studio s2 = new Studio("Universal Pictures", "New York");
        Movie m5 = new Movie("Jurassic Park", 2.1, s2);
        Movie m6 = new Movie("The Lost World", 2.2, s2);
        Console.WriteLine("Le nom du spectateur est : " + v1.GetFirstName() + " " + v1.GetLastName());
        Console.WriteLine("L'email du spectateur est : " + v1.GetEmail());
        Console.WriteLine("Le nom des studios par film de la playlist sont : ");
        Console.WriteLine("- " + m5.GetTitle() + " : " + s2.GetName() + " à " + s2.GetCity());
        Console.WriteLine("- " + m6.GetTitle() + " : " + s2.GetName() + " à " + s2.GetCity());
        WatchList w1 = new WatchList("Films à regarder", v1.GetFirstName() + " " + v1.GetLastName(), m5.GetTitle() + ", " + m6.GetTitle());
        w1.DisplayMovie();
    }
}

