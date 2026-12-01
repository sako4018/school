class Question
{
    protected string text;
    protected int maxPoints;
    protected int points;

    public Question(string text, int maxPoints)
    {
        this.text = text;
        this.maxPoints = maxPoints;
        points = 0;
    }

    public virtual void Ask()
    {
    }

    public int Grade()
    {
        return points;
    }
}

class YesNoQuestion : Question
{
    private bool correctAnswer;

    public YesNoQuestion(string text, int maxPoints, bool correctAnswer) : base(text, maxPoints)
    {
        this.correctAnswer = correctAnswer;
    }

    public override void Ask()
    {
        Console.Write($"{text} (yes/no): ");
        string answer = Console.ReadLine().Trim().ToLower();
        bool userAnswer = answer == "yes";
        if (userAnswer == correctAnswer)
        {
            points = maxPoints;
        }
        else
        {
            points = 0;
        }
    }
}
