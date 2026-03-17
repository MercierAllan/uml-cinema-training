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
    public void SetName(string n)
    {
        name = n;
    }

    public List<Movie> GetMovies()
    {
        return movies;
    }
    public void SetMovies(List<Movie> m)
    {
        movies = m;
    }
}