using System.Globalization; //чтобы дата выводилась по русски

namespace DigitalClockIvanova;

public class ClockDrawable : IDrawable
{
    public DateTime Time { get; set; } = DateTime.Now;

    private static readonly CultureInfo Ru = new("ru-RU");
    private static readonly Color OnColor = Color.FromArgb("#FF0099");

    private static readonly string[] Digits =
    {
        "abcdef", "bc", "abdeg", "abcdg", "bcfg",
        "acdfg", "acdefg", "abc", "abcdefg", "abcdfg"
    };

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        float margin = 10f;
        var panel = new RectF(
            margin, 
            margin, 
            dirtyRect.Width - 2 * margin, 
            dirtyRect.Height - 2 * margin
        );

        //размер цифр
        float dw = Math.Min(
            panel.Width * 0.9f / 8f, //90% ширины делим на 8
            panel.Height * 0.45f / 1.8f //в высоту цифра больше в 1,8 раза и занимает не более 45%
        );

        float dh = dw * 1.8f; //высота больше в 1,8 раза
        float gap = dw * 0.2f; //промежуток занимает 20%
        float colonW = dw * 0.3f; //место для :
        float totalW = 8 * dw; //ширина всего ряда

        float startX = panel.X + (panel.Width - totalW) / 2f;
        float y = panel.Y + (panel.Height - dh) / 2f - dh * 0.12f;

        //рисуем цифры
        string text = Time.ToString("HHmmss");
        float x = startX;
        for (int i = 0; i < 6; i++)
        {
            DrawDigit(canvas, x, y, dw, dh, text[i]);
            x += dw + gap;

            if (i == 1 || i == 3)
            {
                DrawColon(canvas, x, y, colonW, dw, dh);
                x += colonW + gap;
            }
        }

        //дата
        canvas.FontColor = Color.FromArgb("#FFCCFF");
        canvas.FontSize = dw * 0.28f;
        canvas.DrawString(Time.ToString("dddd, d MMMM yyyy", Ru),
            startX, y + dh + dw * 0.3f, totalW, dw * 0.45f,
            HorizontalAlignment.Center, VerticalAlignment.Center);
    }

    //одна цифра из 7 сегментов
    private static void DrawDigit(ICanvas canvas, float x, float y, float dw, float dh, char ch)
    {
        string mask = Digits[ch - '0'];
        float t = dw * 0.17f;      // толщина сегмента
        float e = t * 0.6f;        // отступ от углов
        float mid = y + dh / 2f;
        float g = t * 0.1f;        // зазор в середине

        HSeg(canvas, x + e, x + dw - e, y + t / 2, t, mask.Contains('a'));
        HSeg(canvas, x + e, x + dw - e, mid, t, mask.Contains('g'));
        HSeg(canvas, x + e, x + dw - e, y + dh - t / 2, t, mask.Contains('d'));

        VSeg(canvas, x + t / 2, y + e, mid - g, t, mask.Contains('f'));
        VSeg(canvas, x + dw - t / 2, y + e, mid - g, t, mask.Contains('b'));
        VSeg(canvas, x + t / 2, mid + g, y + dh - e, t, mask.Contains('e'));
        VSeg(canvas, x + dw - t / 2, mid + g, y + dh - e, t, mask.Contains('c'));
    }

    // Мигающее двоеточие (горит первую половину секунды)
    private void DrawColon(ICanvas canvas, float x, float y, float colonW, float dw, float dh)
    {
        bool lit = Time.Millisecond < 500;
        float r = dw * 0.085f; //радиус каждой точки двоеточия
        float cx = x + colonW / 2f; //середина двоеточия

        //высота 1 точки 30% высоты цифры, другая 70%
        foreach (float cy in new[] { y + dh * 0.3f, y + dh * 0.7f })
        {
            canvas.SaveState(); //запоминаем текущее значение холста
            if (lit)
            {
                canvas.SetShadow(new SizeF(0, 0), 14, OnColor.WithAlpha(0.9f)); //тень прямо под цифрой, 14 степень размытия, 90% непрозрачности
                canvas.FillColor = OnColor;
            }
            else
            {
                canvas.FillColor = OnColor.WithAlpha(0.07f);
            }
            canvas.FillCircle(cx, cy, r);
            canvas.RestoreState();
        }
    }

    // Горизонтальный сегмент
    private static void HSeg(ICanvas canvas, float x0, float x1, float yc, float t, bool lit)
    {
        var p = new PathF();
        p.MoveTo(x0, yc);
        p.LineTo(x0 + t / 2, yc - t / 2);
        p.LineTo(x1 - t / 2, yc - t / 2);
        p.LineTo(x1, yc);
        p.LineTo(x1 - t / 2, yc + t / 2);
        p.LineTo(x0 + t / 2, yc + t / 2);
        p.Close();
        FillSegment(canvas, p, lit);
    }

    // Вертикальный сегмент
    private static void VSeg(ICanvas canvas, float xc, float y0, float y1, float t, bool lit)
    {
        var p = new PathF();
        p.MoveTo(xc, y0);
        p.LineTo(xc + t / 2, y0 + t / 2);
        p.LineTo(xc + t / 2, y1 - t / 2);
        p.LineTo(xc, y1);
        p.LineTo(xc - t / 2, y1 - t / 2);
        p.LineTo(xc - t / 2, y0 + t / 2);
        p.Close();
        FillSegment(canvas, p, lit);
    }
    private static void FillSegment(ICanvas canvas, PathF path, bool lit)
    {
        canvas.SaveState();
        if (lit)
        {
            canvas.SetShadow(new SizeF(0, 0), 14, OnColor.WithAlpha(0.9f));
            canvas.FillColor = OnColor;
        }
        else
        {
            canvas.FillColor = OnColor.WithAlpha(0.07f);
        }
        canvas.FillPath(path);
        canvas.RestoreState();
    }
}