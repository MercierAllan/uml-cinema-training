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