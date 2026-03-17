class Series : Media
{
    private int seasonCount;
    public Series(string t, double d, int sc) : base(t, d)
    {
        seasonCount = sc;
    }
    public int GetSeasonCount()
    {
        return seasonCount;
    }
    public void SetSeasonCount(int sc)
    {
        seasonCount = sc;
    }

}