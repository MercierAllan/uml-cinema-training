class Director
{
    private string firstName;
    private string lastName;
    private string country;
    public Director(string fn, string ln, string c)
    {
        firstName = fn;
        lastName = ln;
        country = c;
    }
    public Director (string fn, string ln)
    {
        firstName = fn;
        lastName = ln;
        country = "";
    }
    public string GetFirstName()
    {
        return firstName;
    }
    public string GetLastName()
    {
        return lastName;
    }
    public string GetCountry()
    {
        return country;
    }
}
