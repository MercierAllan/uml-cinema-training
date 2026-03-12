namespace uml_cinema_training;

class Program
{
    static void Main(string[] args)
    {
        Movie m1 = new Movie("The Matrix", 2.5);
        Console.WriteLine("Le nom du film est : " + m1.GetTitle());
        Console.WriteLine("La durée du film est : " + m1.GetDuration() + " heures");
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
