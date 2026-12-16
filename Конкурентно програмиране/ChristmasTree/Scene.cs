using System.Text;

namespace ChristmasTree
{
    // Цялата сцена. Нишките променят данните тук, а рисуващата нишка ги чете.
    // Всеки достъп до данните става в lock(Lock), за да няма race condition.
    class Scene
    {
        public const int Width = 64;
        public const int Height = 30;
        public const int GroundRow = 25;   // от този ред надолу е подът
        public const int TreeTop = 2;      // ред на върха на елхата
        public const int TreeRows = 18;    // колко реда е елхата
        public const int CenterX = 32;

        // ANSI 256 цвята
        public const int WallColor = 233;
        public static int[] LightColors = { 196, 208, 226, 46, 51, 33, 129, 201 };
        public static int[] FlameColors = { 202, 208, 220 };

        public object Lock = new object();

        // Споделени данни
        public List<Snowflake> WindowFlakes = new List<Snowflake>();   // сняг само в прозореца
        public List<Ornament> Ornaments = new List<Ornament>();
        public int StarFrame = 0;

        // Какво е запалила нишката PowerOn
        public int LitCount = 0;        // колко лампички светят
        public bool StarLit = false;
        public bool FireLit = false;

        // Пожеланието, което нишката Wish изписва буква по буква
        public const string WishMessage = "Весела Коледа и щастлива Нова година!";
        public string WishText = "";

        // Огънят в камината: [ред отдолу нагоре 0..3, колона 0..6]; '\0' = празно
        public char[,] FlameChars = new char[4, 7];
        public int[,] FlameColorsGrid = new int[4, 7];

        // Буфер за един кадър: символ, цвят на буквата и цвят на фона
        char[,] chars = new char[Height, Width];
        int[,] fg = new int[Height, Width];
        int[,] bg = new int[Height, Width];

        public Scene()
        {
            Random random = new Random();
            for (int i = 0; i < 18; i++)
            {
                WindowFlakes.Add(NewWindowFlake(random, 4 + random.Next(8)));
            }
            TreePainter.CreateOrnaments(Ornaments, random);
        }

        // Колко е широка половината елха на даден ред (на 3 етажа)
        public static int HalfWidth(int row)
        {
            return (row % 6) * 2 + (row / 6) * 3;
        }

        public Snowflake NewWindowFlake(Random random, int y)
        {
            char[] symbols = { '*', '.', '·' };
            Snowflake f = new Snowflake();
            f.X = 3 + random.Next(11);
            f.Y = y;
            f.Speed = 0.15 + random.NextDouble() * 0.45;
            f.Symbol = symbols[random.Next(symbols.Length)];
            return f;
        }

        // Пише една клетка (цветът на фона остава)
        public void Put(int x, int y, char c, int fgColor)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
            {
                return;
            }
            chars[y, x] = c;
            fg[y, x] = fgColor;
        }

        public void Put(int x, int y, char c, int fgColor, int bgColor)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
            {
                return;
            }
            chars[y, x] = c;
            fg[y, x] = fgColor;
            bg[y, x] = bgColor;
        }

        public void PutText(int x, int y, string text, int fgColor)
        {
            for (int i = 0; i < text.Length; i++)
            {
                Put(x + i, y, text[i], fgColor);
            }
        }

        public void PutText(int x, int y, string text, int fgColor, int bgColor)
        {
            for (int i = 0; i < text.Length; i++)
            {
                Put(x + i, y, text[i], fgColor, bgColor);
            }
        }

        // Рисува всичко в буфера. Вика се само в lock(Lock).
        public void Draw()
        {
            // Празна стена
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    chars[y, x] = ' ';
                    fg[y, x] = 255;
                    bg[y, x] = WallColor;
                }
            }

            RoomPainter.Paint(this);
            TreePainter.Paint(this);
            DrawWish();
        }

        // Пожеланието на пода под елхата, с мигащ курсор докато се пише
        void DrawWish()
        {
            int x = (Width - WishMessage.Length) / 2;
            int y = GroundRow + 2;
            // празно място за целия надпис, за да не минава линията на пода през него
            PutText(x - 1, y, new string(' ', WishMessage.Length + 2), 255);
            PutText(x, y, WishText, 222);
            if (WishText.Length < WishMessage.Length)
            {
                Put(x + WishText.Length, y, '_', 222);
            }
        }

        // Превръща буфера в един низ с ANSI цветове, за да се изпише наведнъж
        public string BuildFrame()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("\x1b[H");
            int lastFg = -1;
            int lastBg = -1;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (fg[y, x] != lastFg || bg[y, x] != lastBg)
                    {
                        sb.Append("\x1b[38;5;" + fg[y, x] + ";48;5;" + bg[y, x] + "m");
                        lastFg = fg[y, x];
                        lastBg = bg[y, x];
                    }
                    sb.Append(chars[y, x]);
                }
                sb.Append("\x1b[0m");
                lastFg = -1;
                lastBg = -1;
                if (y < Height - 1)
                {
                    sb.Append("\r\n");
                }
            }
            return sb.ToString();
        }
    }
}
