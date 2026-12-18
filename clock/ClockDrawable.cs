using Microsoft.Maui.Graphics;

namespace MyMauiApp;

public class ClockDrawable : IDrawable
{
    string[] digits =
    {
        "abcdef",  // 0
        "bc",      // 1
        "abdeg",   // 2
        "abcdg",   // 3
        "bcfg",    // 4
        "acdfg",   // 5
        "acdefg",  // 6
        "abc",     // 7
        "abcdefg", // 8
        "abcdfg"   // 9
    };

    void Digit(ICanvas c, int x, int number)
    {
        string s = digits[number];
        if (s.Contains('a')) c.DrawLine(x, 10, x+30, 10);
        if (s.Contains('b')) c.DrawLine(x+30, 10, x+30, 50);
        if (s.Contains('c')) c.DrawLine(x+30, 50, x+30, 90);
        if (s.Contains('d')) c.DrawLine(x, 90, x+30, 90);
        if (s.Contains('e')) c.DrawLine(x, 50, x, 90);
        if (s.Contains('f')) c.DrawLine(x, 10, x, 50);
        if (s.Contains('g')) c.DrawLine(x, 50, x+30, 50);
    }
    public void Draw(ICanvas c, RectF area)
    {

        float scale = Math.Min(area.Width / 320f, area.Height / 100f);

        float x = (area.Width - 320 * scale) / 2;
        float y = (area.Height - 100 * scale) / 2;

        c.Translate(x, y);
        c.Scale(scale, scale);
        c.StrokeColor = Colors.Lime;
        c.StrokeSize = 5;
        c.FillColor = Colors.Lime;

        var time = DateTime.Now;


        Digit(c, 10,  time.Hour / 10);
        Digit(c, 55,  time.Hour % 10);
        Digit(c, 120, time.Minute / 10);
        Digit(c, 165, time.Minute % 10);
        Digit(c, 230, time.Second / 10);
        Digit(c, 275, time.Second % 10);

        c.FillCircle(102, 35, 4);
        c.FillCircle(102, 65, 4);
        c.FillCircle(212, 35, 4);
        c.FillCircle(212, 65, 4);
    }
}
