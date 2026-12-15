using System.Text;

namespace ChristmasTree
{
    class Program
    {
        static Scene scene = new Scene();

        // volatile, за да видят всички нишки веднага, че трябва да спрат
        static volatile bool running = true;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            if (Console.WindowWidth < Scene.Width || Console.WindowHeight < Scene.Height)
            {
                Console.WriteLine("Увеличи прозореца на терминала поне до "
                    + Scene.Width + " x " + Scene.Height + " и пусни пак.");
                Console.WriteLine("Сега е " + Console.WindowWidth + " x " + Console.WindowHeight + ".");
                return;
            }

            Console.CursorVisible = false;
            Console.Write("\x1b[0m\x1b[2J");
            Console.CancelKeyPress += OnCancel;

            // Всяка част от сцената има собствена нишка
            Thread[] threads = new Thread[]
            {
                new Thread(WindowSnow) { Name = "WindowSnow" },
                new Thread(Lights) { Name = "Lights" },
                new Thread(Star) { Name = "Star" },
                new Thread(Fire) { Name = "Fire" },
                new Thread(Render) { Name = "Render" }
            };

            for (int i = 0; i < threads.Length; i++)
            {
                threads[i].Start();
            }

            // Главната нишка чака натискане на клавиш
            while (running)
            {
                if (Console.KeyAvailable)
                {
                    Console.ReadKey(true);
                    running = false;
                }
                Thread.Sleep(50);
            }

            for (int i = 0; i < threads.Length; i++)
            {
                threads[i].Join();
            }

            Console.Write("\x1b[0m\x1b[2J\x1b[H");
            Console.CursorVisible = true;
            Console.WriteLine("Весела Коледа!");
        }

        static void OnCancel(object? sender, ConsoleCancelEventArgs e)
        {
            // Ctrl+C: не убиваме програмата веднага, а спираме нишките спокойно
            e.Cancel = true;
            running = false;
        }

        // Снегът в прозореца пада и леко се клати наляво-надясно
        static void WindowSnow()
        {
            Random random = new Random(); // Random не е thread-safe, затова всяка нишка има свой
            while (running)
            {
                lock (scene.Lock)
                {
                    for (int i = 0; i < scene.WindowFlakes.Count; i++)
                    {
                        Snowflake f = scene.WindowFlakes[i];
                        f.Y += f.Speed;
                        int wind = random.Next(10);
                        if (wind == 0)
                        {
                            f.X -= 1;
                        }
                        else if (wind == 1)
                        {
                            f.X += 1;
                        }
                        // излезе ли от прозореца, влиза от другата страна
                        if (f.X < 3)
                        {
                            f.X = 13;
                        }
                        if (f.X > 13)
                        {
                            f.X = 3;
                        }
                        if (f.Y >= 11)
                        {
                            scene.WindowFlakes[i] = scene.NewWindowFlake(random, 4);
                        }
                    }
                }
                Thread.Sleep(80);
            }
        }

        // Лампичките сменят цвета си и понякога угасват
        static void Lights()
        {
            Random random = new Random();
            while (running)
            {
                lock (scene.Lock)
                {
                    for (int i = 0; i < scene.Ornaments.Count; i++)
                    {
                        Ornament o = scene.Ornaments[i];
                        o.ColorIndex = (o.ColorIndex + 1) % Scene.LightColors.Length;
                        o.On = random.Next(6) != 0;
                    }
                }
                Thread.Sleep(400);
            }
        }

        // Звездата на върха мига
        static void Star()
        {
            while (running)
            {
                lock (scene.Lock)
                {
                    scene.StarFrame++;
                }
                Thread.Sleep(300);
            }
        }

        // Огънят в камината гори: всяка колона е с различна височина
        static void Fire()
        {
            Random random = new Random();
            string symbols = "()^*',";
            while (running)
            {
                lock (scene.Lock)
                {
                    for (int i = 0; i < 7; i++)
                    {
                        int height = 1 + random.Next(4);
                        for (int k = 0; k < 4; k++)
                        {
                            if (k < height)
                            {
                                scene.FlameChars[k, i] = symbols[random.Next(symbols.Length)];
                                scene.FlameColorsGrid[k, i] = Scene.FlameColors[Math.Min(2, k + random.Next(2))];
                            }
                            else
                            {
                                scene.FlameChars[k, i] = '\0';
                            }
                        }
                    }
                }
                Thread.Sleep(100);
            }
        }

        // Само тази нишка пише в конзолата
        static void Render()
        {
            while (running)
            {
                string frame;
                lock (scene.Lock)
                {
                    scene.Draw();
                    frame = scene.BuildFrame();
                }
                // Писането е извън lock-а, за да не чакат другите нишки
                Console.Write(frame);
                Thread.Sleep(50);
            }
        }
    }
}
