using Microsoft.Maui.Graphics;

namespace Beat_Legend;

public class VinylDrawable : IDrawable
{
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        float size = Math.Min(dirtyRect.Width, dirtyRect.Height);

        float cx = dirtyRect.Center.X;
        float cy = dirtyRect.Center.Y;

        // Disque
        canvas.FillColor = Colors.Black;
        canvas.FillCircle(cx, cy, size * 0.46f);

        // Sillons
        canvas.StrokeColor = Color.FromArgb("#222222");
        canvas.StrokeSize = 1;

        for (int i = 1; i < 8; i++)
        {
            float radius = size * (0.08f + i * 0.045f);
            canvas.DrawCircle(cx, cy, radius);
        }

        // Étiquette centrale
        canvas.FillColor = Color.FromArgb("#E6E0D5");
        canvas.FillCircle(cx, cy, size * 0.13f);

        // Centre
        canvas.FillColor = Color.FromArgb("#777777");
        canvas.FillCircle(cx, cy, size * 0.035f);


    }
}
