namespace ChristmasTree;

// Рисува стаята: под, прозорец и камина
static class RoomPainter
{
    public static void Paint(Scene s)
    {
        DrawFloor(s);
        DrawWindow(s);
        DrawFireplace(s);
    }

    // Под: редове 25..29
    private static void DrawFloor(Scene s)
    {
        for (int y = 25; y < 30; y++)
        {
            for (int x = 0; x < Scene.Width; x++)
            {
                if ((y - 25) % 2 == 0)
                {
                    s.Put(x, y, '═', 236, 234);
                }
                else
                {
                    s.Put(x, y, ' ', 236, 234);
                }
            }
        }
    }

    // Прозорец със сняг и снежен човек
    private static void DrawWindow(Scene s)
    {
        // Тъмна вътрешност
        for (int y = 4; y <= 11; y++)
        {
            for (int x = 3; x <= 13; x++)
            {
                s.Put(x, y, ' ', 255, 16);
            }
        }

        // Снежинки
        for (int i = 0; i < s.WindowFlakes.Count; i++)
        {
            Snowflake f = s.WindowFlakes[i];
            s.Put((int)f.X, (int)f.Y, f.Symbol, 189);
        }

        // Земя
        for (int x = 3; x <= 13; x++)
        {
            s.Put(x, 11, '▁', 255);
        }

        // Снежен човек
        s.Put(5, 8, 'o', 255);
        s.PutText(4, 9, "( )", 255);
        s.PutText(3, 10, "(   )", 255);
        s.Put(6, 8, '>', 208);

        // Рамка
        s.PutText(2, 3, "┌─────┬─────┐", 103, 234);
        s.PutText(2, 12, "└─────┴─────┘", 103, 234);
        for (int y = 4; y <= 11; y++)
        {
            s.Put(2, y, '│', 103, 234);
            s.Put(14, y, '│', 103, 234);
            s.Put(8, y, '│', 103);
        }
    }

    // Камина с огън
    private static void DrawFireplace(Scene s)
    {
        // Тухли
        for (int y = 16; y <= 24; y++)
        {
            for (int x = 50; x <= 62; x++)
            {
                if ((x + (y % 2) * 2) % 4 == 0)
                {
                    s.Put(x, y, '│', 236, 238);
                }
                else
                {
                    s.Put(x, y, '▁', 236, 238);
                }
            }
        }

        // Полица
        for (int x = 49; x <= 63; x++)
        {
            s.Put(x, 15, '▄', 247);
        }

        // Отвор
        for (int y = 19; y <= 24; y++)
        {
            for (int x = 53; x <= 59; x++)
            {
                s.Put(x, y, ' ', 255, 232);
            }
        }

        // Огън
        for (int k = 0; k < 4; k++)
        {
            for (int i = 0; i < 7; i++)
            {
                // огънят се вижда чак когато PowerOn го запали
                if (s.FireLit && s.FlameChars[k, i] != '\0')
                {
                    s.Put(53 + i, 24 - k, s.FlameChars[k, i], s.FlameColorsGrid[k, i]);
                }
            }
        }
    }
}
