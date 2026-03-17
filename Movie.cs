using System.Runtime.CompilerServices;

class Movie
{
    private string title;
    private double duration;
    public Movie(string t, double d)
    {
        title = t;
        duration = d;
    }
    public Movie(string t, double d, Director d1)
    {
        title = t;
        duration = d;
        Director director = d1;
    }
    public Movie(string t, double d, Studio s1)
    {
        title = t;
        duration = d;
        Studio studio = s1;
    }
    public string GetTitle()
    {
        return title;
    }
    public void SetTitle(string t)
    {
        title = t;
    }
    public double GetDuration()
    {
        return duration;
    }
    public void SetDuration(double d)
    {
        duration = d;
    }
}