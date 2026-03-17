class WatchList
{
    private string name;
    private string viewer;
    private string movies;

    public WatchList(string n, string v, string m)
    {
        name = n;
        viewer = v;
        movies = m;
    }
    public string GetName()
    {
        return name;
    }
    public void SetName(string n)
    {
        name = n;
    }
    public string GetViewer()
    {
        return viewer;
    }
    public void SetViewer(string v)
    {
        viewer = v;
    }
    public string GetMovies()
    {
        return movies;
    }
    public void SetMovies(string m)
    {
        movies = m;
    }
    public void AddMovie(Movie movie)
    {
        movies += ", " + movie.GetTitle();
    }
    public void DisplayMovie()
    {
        Console.WriteLine("WatchList: " + name);
        Console.WriteLine("Viewer: " + viewer);
        Console.WriteLine("Movies: " + movies);
    }
}