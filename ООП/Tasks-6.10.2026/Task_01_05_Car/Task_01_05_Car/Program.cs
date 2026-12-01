namespace Task_01_05_Car
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Cars> cars = new List<Cars>();
            bool running = true;

            while (running)
            {
                Console.WriteLine("Enter 1 for standard");
                Console.WriteLine("Enter 2 for tuning");
                Console.WriteLine("Enter 3 for custom");
                Console.WriteLine("Enter 4 for exit");
                Console.Write("Enter: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Model: ");
                        string model = Console.ReadLine();
                        Console.Write("Engine: ");
                        string engine = Console.ReadLine();
                        cars.Add(new Cars(model, engine));
                        break;
                    case 2:
                        Console.Write("Tuning: ");
                        string tuning = Console.ReadLine();
                        cars.Add(new Cars(tuning));
                        break;
                    case 3:
                        Console.Write("Model: ");
                        string m = Console.ReadLine();
                        Console.Write("Engine: ");
                        string e = Console.ReadLine();
                        Console.Write("Tuning: ");
                        string t = Console.ReadLine();
                        Console.Write("Wheels: ");
                        int wheels = Convert.ToInt32(Console.ReadLine());
                        if (wheels <= 0)
                        {
                            Console.WriteLine("Wheels must be positive.");
                        }
                        else
                        {
                            cars.Add(new Cars(m, e, t, wheels));
                        }
                        break;
                    case 4:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Wrong choice.");
                        break;
                }
            }

            Console.WriteLine("Warehouse:");
            foreach (Cars car in cars)
            {
                car.Print();
            }
        }
    }
}
