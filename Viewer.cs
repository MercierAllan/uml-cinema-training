class Viewer
{
    private string firstName;
    private string lastName;
    private string email;
    public Viewer(string fn, string ln, string e)
    {
        firstName = fn;
        lastName = ln;
        email = e;
    }
    public string GetFirstName()
    {
        return firstName;
    }
    public void SetFirstName(string fn)
    {
        firstName = fn;
    }
    public string GetLastName()
    {
        return lastName;
    }
    public void SetLastName(string ln)
    {
        lastName = ln;
    }
    public string GetEmail()
    {
        return email;
    }
    public void SetEmail(string e)
    {
        email = e;
    }
}