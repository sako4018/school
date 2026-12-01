class Athlete
{
    public string Name;
    public string Sport;
    public int Wins;
    public int Losses;
    public int Rating;

    public Athlete()
    {
        Name = "";
        Sport = "";
        Wins = 0;
        Losses = 0;
        Rating = 0;
    }

    public Athlete(string name, string sport)
    {
        Name = name;
        Sport = sport;
        Wins = 0;
        Losses = 0;
        Rating = 0;
    }

    public Athlete(string name, string sport, int wins, int losses, int rating)
    {
        if (wins < 0 || losses < 0 || rating < 0 || rating > 100)
        {
            throw new ArgumentException("Wrong wins, losses or rating.");
        }
        Name = name;
        Sport = sport;
        Wins = wins;
        Losses = losses;
        Rating = rating;
    }

    public void RecordWin()
    {
        Wins++;
    }

    public void RecordLoss()
    {
        Losses++;
    }

    public void UpdateRating()
    {
        int result = Wins * 5 - Losses * 2;
        if (result < 0)
        {
            result = 0;
        }
        if (result > 100)
        {
            result = 100;
        }
        Rating = result;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"{Name} | {Sport} | wins: {Wins} | losses: {Losses} | rating: {Rating}");
    }
}

class Team
{
    private List<Athlete> athletes = new List<Athlete>();

    public void AddAthlete(Athlete a)
    {
        if (a != null)
        {
            athletes.Add(a);
        }
    }

    public Athlete FindAthlete(string name)
    {
        foreach (Athlete a in athletes)
        {
            if (a.Name == name)
            {
                return a;
            }
        }
        return null;
    }

    public double GetAverageRating()
    {
        if (athletes.Count == 0)
        {
            Console.WriteLine("No athletes");
            return 0;
        }
        double total = 0;
        foreach (Athlete a in athletes)
        {
            total = total + a.Rating;
        }
        return total / athletes.Count;
    }

    public Athlete GetTopAthlete()
    {
        if (athletes.Count == 0)
        {
            return null;
        }
        Athlete top = athletes[0];
        foreach (Athlete a in athletes)
        {
            if (a.Rating > top.Rating)
            {
                top = a;
            }
        }
        return top;
    }

    public void RemoveAthlete(string name)
    {
        Athlete a = FindAthlete(name);
        if (a != null)
        {
            athletes.Remove(a);
        }
    }

    public void DisplayAllAthletes()
    {
        foreach (Athlete a in athletes)
        {
            a.DisplayInfo();
        }
    }
}

class Program
{
    static void Main()
    {
        Team team = new Team();
        Console.WriteLine("Average rating (empty):");
        team.GetAverageRating();

        Athlete petar = new Athlete("Petar", "Football");
        Athlete elena = new Athlete("Elena", "Tennis");
        Athlete nikolay = new Athlete("Nikolay", "Swimming", 3, 1, 10);
        team.AddAthlete(petar);
        team.AddAthlete(elena);
        team.AddAthlete(nikolay);

        petar.RecordWin();
        petar.RecordWin();
        petar.RecordLoss();
        elena.RecordWin();
        for (int i = 0; i < 25; i++)
        {
            nikolay.RecordWin();
        }
        elena.RecordLoss();
        elena.RecordLoss();
        elena.RecordLoss();

        petar.UpdateRating();
        elena.UpdateRating();
        nikolay.UpdateRating();

        Console.WriteLine("All athletes:");
        team.DisplayAllAthletes();

        Console.WriteLine("Average rating: " + team.GetAverageRating().ToString("F2"));

        Athlete top = team.GetTopAthlete();
        Console.WriteLine("Top athlete: " + top.Name);

        if (team.FindAthlete("Elena") != null)
        {
            Console.WriteLine("Find Elena: found");
        }
        else
        {
            Console.WriteLine("Find Elena: none");
        }
        team.RemoveAthlete("Elena");
        if (team.FindAthlete("Elena") != null)
        {
            Console.WriteLine("Find Elena after remove: found");
        }
        else
        {
            Console.WriteLine("Find Elena after remove: none");
        }
    }
}
