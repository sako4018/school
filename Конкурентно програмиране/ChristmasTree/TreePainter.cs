namespace ChristmasTree;

// Рисува елхата, лампичките, звездата и подаръците
static class TreePainter
{
    static char[,] treeChars = new char[Scene.Height, Scene.Width];
    static int[,] treeColors = new int[Scene.Height, Scene.Width];
    static bool built = false;

    // Построява елхата само веднъж
    static void BuildTree()
    {
        if (built)
        {
            return;
        }
        built = true;

        Random random = new Random(9);
        for (int row = 0; row < Scene.TreeRows; row++)
        {
            int y = Scene.TreeTop + row;
            int half = Scene.HalfWidth(row);
            for (int x = Scene.CenterX - half; x <= Scene.CenterX + half; x++)
            {
                char c;
                if (half == 0)
                {
                    c = '^';
                }
                else if (x == Scene.CenterX - half)
                {
                    c = '/';
                }
                else if (x == Scene.CenterX + half)
                {
                    c = '\\';
                }
                else if (random.Next(3) == 0)
                {
                    c = '^';
                }
                else
                {
                    c = '*';
                }

                int color = 28;
                if (random.Next(2) == 0)
                {
                    color = 34;
                }

                treeChars[y, x] = c;
                treeColors[y, x] = color;
            }
        }
    }

    // Създава лампичките по елхата
    public static void CreateOrnaments(List<Ornament> list, Random random)
    {
        BuildTree();
        for (int row = 1; row < Scene.TreeRows; row++)
        {
            int half = Scene.HalfWidth(row);
            for (int x = Scene.CenterX - half + 1; x <= Scene.CenterX + half - 1; x++)
            {
                if (random.Next(5) == 0)
                {
                    Ornament o = new Ornament();
                    o.X = x;
                    o.Y = Scene.TreeTop + row;
                    o.ColorIndex = random.Next(Scene.LightColors.Length);
                    o.On = true;
                    list.Add(o);
                }
            }
        }
    }

    public static void Paint(Scene s)
    {
        BuildTree();

        // 1. Елхата
        for (int y = 0; y < Scene.Height; y++)
        {
            for (int x = 0; x < Scene.Width; x++)
            {
                if (treeChars[y, x] != '\0')
                {
                    s.Put(x, y, treeChars[y, x], treeColors[y, x]);
                }
            }
        }

        // 2. Лампичките
        for (int i = 0; i < s.Ornaments.Count; i++)
        {
            Ornament o = s.Ornaments[i];
            // PowerOn пали лампичките една по една: първите LitCount светят
            if (i < s.LitCount && o.On)
            {
                s.Put(o.X, o.Y, '●', Scene.LightColors[o.ColorIndex]);
            }
            else
            {
                s.Put(o.X, o.Y, 'o', 240);
            }
        }

        // 3. Стъбло
        for (int y = Scene.TreeTop + Scene.TreeRows; y <= Scene.GroundRow - 1; y++)
        {
            for (int x = Scene.CenterX - 2; x <= Scene.CenterX + 2; x++)
            {
                s.Put(x, y, '█', 94);
            }
        }

        // 4. Звезда (докато не е запалена, е тъмна)
        if (!s.StarLit)
        {
            s.Put(Scene.CenterX, 1, '★', 240);
        }
        else
        {
            DrawStar(s);
        }

        // 5. Подаръци
        int c0 = Scene.CenterX;
        Box(s, c0 - 23, 5, 2, 24, 36, 222, true);
        Box(s, c0 - 17, 6, 3, 24, 160, 255, false);
        Box(s, c0 - 16, 4, 1, 21, 214, 160, true);
        Box(s, c0 - 10, 5, 2, 24, 93, 221, true);
        Box(s, c0 + 4, 6, 3, 24, 33, 221, false);
        Box(s, c0 + 5, 4, 1, 21, 167, 255, true);
        Box(s, c0 + 11, 5, 2, 24, 78, 167, true);
    }

    // Светеща звезда, която мига
    static void DrawStar(Scene s)
    {
        int starColor = 226;
        if (s.StarFrame % 2 == 1)
        {
            starColor = 214;
        }
        s.Put(Scene.CenterX, 1, '★', starColor);
        if (s.StarFrame % 4 < 2)
        {
            s.Put(Scene.CenterX - 2, 1, '-', 229);
            s.Put(Scene.CenterX + 2, 1, '-', 229);
            s.Put(Scene.CenterX, 0, '|', 229);
        }
    }

    // Подарък с лента и по желание фиба
    static void Box(Scene s, int x, int w, int h, int bottom, int boxColor, int ribbonColor, bool bow)
    {
        int top = bottom - h + 1;
        int mid = x + w / 2;
        for (int y = top; y <= bottom; y++)
        {
            for (int xx = x; xx < x + w; xx++)
            {
                if (xx == mid || y == top)
                {
                    s.Put(xx, y, '█', ribbonColor);
                }
                else
                {
                    s.Put(xx, y, '█', boxColor);
                }
            }
        }

        if (bow)
        {
            s.Put(mid - 1, top - 1, '\\', ribbonColor);
            s.Put(mid, top - 1, 'o', ribbonColor);
            s.Put(mid + 1, top - 1, '/', ribbonColor);
        }
    }
}
