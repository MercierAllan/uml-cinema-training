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
    public string GetTitle()
    {
        return title;
    }
    public double GetDuration()
    {
        return duration;
    }
}