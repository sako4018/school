namespace Task_01_06_Exercises
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Task 1 and 2: test");
            Test test = new Test();
            test.AddQuestion(new YesNoQuestion("Is C# object oriented?", 2, true));
            test.AddQuestion(new YesNoQuestion("Is rand() part of C#?", 3, false));
            test.AddQuestion(new YesNoQuestion("Can a class have many constructors?", 1, true));
            test.Shuffle();
            test.DoTest();
            Console.WriteLine($"Your points: {test.GradeTest()}");

            Console.WriteLine("Task 3: time");
            Time time1 = new Time();
            Time time2 = new Time(9, 5, 3);
            time1.Display();
            time2.Display();

            Console.WriteLine("Task 4: shapes");
            Rectangle rectangle = new Rectangle(3, 4);
            Circle circle = new Circle(2);
            Console.WriteLine($"Rectangle area: {rectangle.Area():F2}");
            Console.WriteLine($"Circle area: {circle.Area():F2}");

            Console.WriteLine("Task 5: student");
            Student student1 = new Student("Ivan", "Petrov", "Ivanov", "123456", "Software", 2);
            Student student2 = new Student("Maria", "Georgieva", "654321");
            student1.PrintInfo();
            student2.PrintInfo();
        }
    }
}
