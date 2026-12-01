class Time
{
    private int hour;
    private int minutes;
    private int seconds;

    public Time()
    {
        hour = 0;
        minutes = 0;
        seconds = 0;
    }

    public Time(int hour, int minutes, int seconds)
    {
        if (hour < 0 || hour > 23 || minutes < 0 || minutes > 59 || seconds < 0 || seconds > 59)
        {
            throw new ArgumentException("Wrong time.");
        }
        this.hour = hour;
        this.minutes = minutes;
        this.seconds = seconds;
    }

    public void Display()
    {
        Console.WriteLine($"{hour:D2}:{minutes:D2}:{seconds:D2}");
    }
}
