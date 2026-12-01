class Game
{
    public string Title;
    public string Genre;
    public double Price;
    public double Rating;
    public int HoursPlayed;

    public Game()
    {
        Title = "";
        Genre = "";
        Price = 0;
        Rating = 0;
        HoursPlayed = 0;
    }

    public Game(string title, string genre)
    {
        Title = title;
        Genre = genre;
        Price = 0;
        Rating = 0;
        HoursPlayed = 0;
    }

    public Game(string title, string genre, double price, double rating, int hours)
    {
        if (price < 0 || rating < 0 || rating > 10 || hours < 0)
        {
            throw new ArgumentException("Wrong price, rating or hours.");
        }
        Title = title;
        Genre = genre;
        Price = price;
        Rating = rating;
        HoursPlayed = hours;
    }

    public void Play(int hours)
    {
        if (hours < 0)
        {
            Console.WriteLine("Hours can not be negative.");
            return;
        }
        HoursPlayed = HoursPlayed + hours;
    }

    public void Discount(double percent)
    {
        if (percent < 0 || percent > 100)
        {
            Console.WriteLine("Percent must be from 0 to 100.");
            return;
        }
        Price = Price - (Price * percent / 100);
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"{Title} | {Genre} | price: {Price:F2} | rating: {Rating} | hours: {HoursPlayed}");
    }
}

class GameLibrary
{
    private List<Game> games = new List<Game>();

    public void AddGame(Game g)
    {
        if (g != null)
        {
            games.Add(g);
        }
    }

    public Game FindGame(string title)
    {
        foreach (Game g in games)
        {
            if (g.Title == title)
            {
                return g;
            }
        }
        return null;
    }

    public Game GetMostPlayedGame()
    {
        if (games.Count == 0)
        {
            return null;
        }
        Game max = games[0];
        foreach (Game g in games)
        {
            if (g.HoursPlayed > max.HoursPlayed)
            {
                max = g;
            }
        }
        return max;
    }

    public double GetAverageRating()
    {
        if (games.Count == 0)
        {
            Console.WriteLine("No games");
            return 0;
        }
        double total = 0;
        foreach (Game g in games)
        {
            total = total + g.Rating;
        }
        return total / games.Count;
    }

    public void RemoveGame(string title)
    {
        Game g = FindGame(title);
        if (g != null)
        {
            games.Remove(g);
        }
    }

    public void ApplyDiscountToGenre(string genre, double percent)
    {
        foreach (Game g in games)
        {
            if (g.Genre == genre)
            {
                g.Discount(percent);
            }
        }
    }

    public void DisplayAllGames()
    {
        foreach (Game g in games)
        {
            g.DisplayInfo();
        }
    }
}

class Program
{
    static void Main()
    {
        GameLibrary library = new GameLibrary();
        Console.WriteLine("Average rating (empty):");
        library.GetAverageRating();

        library.AddGame(new Game("Minecraft", "Sandbox", 50, 9.0, 100));
        library.AddGame(new Game("CS", "Shooter", 30, 8.5, 200));
        library.AddGame(new Game("The Witcher 3", "RPG", 60, 9.5, 300));

        Console.WriteLine("All games:");
        library.DisplayAllGames();

        Console.WriteLine("Play CS for 50 hours:");
        library.FindGame("CS").Play(50);

        Console.WriteLine("Most played game:");
        Game mostPlayed = library.GetMostPlayedGame();
        if (mostPlayed != null)
        {
            Console.WriteLine(mostPlayed.Title);
        }
        else
        {
            Console.WriteLine("none");
        }

        Console.WriteLine("Average rating:");
        Console.WriteLine(library.GetAverageRating().ToString("F2"));

        Console.WriteLine("Discount 20% for RPG:");
        library.ApplyDiscountToGenre("RPG", 20);
        library.DisplayAllGames();

        Console.WriteLine("Remove CS:");
        library.RemoveGame("CS");
        library.DisplayAllGames();

        if (library.FindGame("Tetris") != null)
        {
            Console.WriteLine("Find missing game: found");
        }
        else
        {
            Console.WriteLine("Find missing game: none");
        }
    }
}
