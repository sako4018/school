class Test
{
    private List<Question> questions = new List<Question>();
    private Random random = new Random();

    public void AddQuestion(Question question)
    {
        questions.Add(question);
    }

    public void DoTest()
    {
        foreach (Question question in questions)
        {
            question.Ask();
        }
    }

    public int GradeTest()
    {
        int total = 0;
        foreach (Question question in questions)
        {
            total += question.Grade();
        }
        return total;
    }

    public void Shuffle()
    {
        for (int i = questions.Count - 1; i > 0; i--)
        {
            int j = random.Next(0, i + 1);
            Question temp = questions[i];
            questions[i] = questions[j];
            questions[j] = temp;
        }
    }
}
