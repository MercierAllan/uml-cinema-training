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
    public void SetName(string n)
    {
        name = n;
    }
    public string GetCity()
    {
        return city;
    }
    public void SetCity(string c)
    {
        city = c;
    }
}