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
                new Thread(Render) { Name = "Render" },
                // двете нишки вървят едновременно: едната пали светлините, другата пише пожелание
                new Thread(PowerOn) { Name = "PowerOn" },
                new Thread(Wish) { Name = "Wish" }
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

        // Пали светлините една по една: лампичките, после звездата, накрая огъня
        static void PowerOn()
        {
            Wait(500);
            int count;
            lock (scene.Lock)
            {
                count = scene.Ornaments.Count;
            }

            for (int i = 0; i < count && running; i++)
            {
                lock (scene.Lock)
                {
                    scene.LitCount = i + 1;
                }
                Thread.Sleep(80);
            }

            Wait(400);
            lock (scene.Lock)
            {
                scene.StarLit = true;
            }

            Wait(600);
            lock (scene.Lock)
            {
                scene.FireLit = true;
            }
            // Всичко свети, нишката е свършила работата си и приключва
        }

        // Изписва пожеланието буква по буква, после го трие и започва отначало
        static void Wish()
        {
            string message = Scene.WishMessage;
            while (running)
            {
                for (int i = 1; i <= message.Length && running; i++)
                {
                    lock (scene.Lock)
                    {
                        scene.WishText = message.Substring(0, i);
                    }
                    Thread.Sleep(120);
                }

                Wait(4000);
                lock (scene.Lock)
                {
                    scene.WishText = "";
                }
                Wait(800);
            }
        }

        // Чака, но на малки парчета, за да спре веднага при изход
        static void Wait(int milliseconds)
        {
            int waited = 0;
            while (running && waited < milliseconds)
            {
                Thread.Sleep(50);
                waited += 50;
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
