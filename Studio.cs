class Studio
{
    private string name;
    private string city;
    public Studio(string n, string c)
    {
        name = n;
        city = c;
    }
    public string GetName()
    {
        return name;
    }
    public string GetCity()
    {
        return city;
    }
}