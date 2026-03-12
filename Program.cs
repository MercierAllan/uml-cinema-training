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
class Movie
{
    private string title;
    private double duration;
    public Movie(string t, double d)
    {
        title = t;
        duration = d;
    }
    public string GetTitle()
    {
        return title;
    }
    public double GetDuration()
    {
        return duration;
    }
}
class Director
{
    private string firstName;
    private string lastName;
    private string country;
    public Director(string fn, string ln, string c)
    {
        firstName = fn;
        lastName = ln;
        country = c;
    }
    public string GetFirstName()
    {
        return firstName;
    }
    public string GetLastName()
    {
        return lastName;
    }
    public string GetCountry()
    {
        return country;
    }
}
