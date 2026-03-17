class Media
{
    private string title;
    private double duration;
    public Media(string t, double d)
    {
        title = t;
        duration = d;
    }
    public string GetTitle()
    {
        return title;
    }
    public void SetTitle(string t)
    {
        title = t;
    }
    public double GetDuration()
    {
        return duration;
    }
    public void SetDuration(double d)
    {
        duration = d;
    }
}