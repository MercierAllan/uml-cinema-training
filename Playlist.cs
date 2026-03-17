class Playlist
{
    private string name;
    private List<Movie> movies;

    public Playlist(string n)
    {
        name = n;
        movies = new List<Movie>();
    }

    public void AddMovie(Movie m)
    {
        movies.Add(m);
    }

    public string GetName()
    {
        return name;
    }

    public List<Movie> GetMovies()
    {
        return movies;
    }
}