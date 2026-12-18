using Microsoft.Maui.Graphics;
using AtlasFlow.Pins;

namespace AtlasFlow.Drawables;

// Draws the world map grid and country pins on a MAUI GraphicsView
public class WorldMapDrawables : IDrawable
{
    // List of country pins to render on the canvas
    public List<CountryPin> Pins { get; set; } = new List<CountryPin>();

    // Code of the currently selected country pin (for example, "IE"), or null if none
    public string? SelectedCountryCode { get; set; }

    // Zoom level (1.0f = default zoom)
    public float Scale { get; set; } = 1.0f;

    // Horizontal pan offset in pixels
    public float OffsetX { get; set; } = 0f;

    // Vertical pan offset in pixels
    public float OffsetY { get; set; } = 0f;

    // Renders the ocean background, grid lines, and country pins
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        // Fill background with dark ocean color
        canvas.FillColor = Color.FromArgb("#0F172A");
        canvas.FillRectangle(dirtyRect);

        canvas.SaveState();
        canvas.Translate(OffsetX, OffsetY);
        canvas.Scale(Scale, Scale);

        // Draw subtle latitude and longitude grid lines
        canvas.StrokeColor = Color.FromArgb("#1E293B");
        canvas.StrokeSize = 1f / Scale;

        for (int row = 1; row < 6; row++)
        {
            float y = dirtyRect.Height * (row / 6f);
            canvas.DrawLine(0, y, dirtyRect.Width, y);
        }

        for (int col = 1; col < 12; col++)
        {
            float x = dirtyRect.Width * (col / 12f);
            canvas.DrawLine(x, 0, x, dirtyRect.Height);
        }

        // Draw each country pin
        foreach (CountryPin pin in Pins)
        {
            PointF screenPoint = LatLonToScreen(pin.Latitude, pin.Longitude, dirtyRect);
            bool isSelected = !string.IsNullOrWhiteSpace(SelectedCountryCode)
                              && string.Equals(pin.Code, SelectedCountryCode, StringComparison.OrdinalIgnoreCase);

            canvas.FillColor = isSelected
                ? Color.FromArgb("#38BDF8")
                : Color.FromArgb("#22C55E");

            float radius = (isSelected ? 7f : 4.5f) / Scale;
            canvas.FillCircle(screenPoint.X, screenPoint.Y, radius);

            if (isSelected)
            {
                canvas.StrokeColor = Colors.White;
                canvas.StrokeSize = 2f / Scale;
                canvas.DrawCircle(screenPoint.X, screenPoint.Y, radius + (2f / Scale));
            }
        }

        canvas.RestoreState();
    }

    // Converts latitude (-90..90) and longitude (-180..180) to canvas (X, Y) coordinates
    public static PointF LatLonToScreen(double latitude, double longitude, RectF bounds)
    {
        double clampedLat = Math.Clamp(latitude, -90.0, 90.0);
        double clampedLon = Math.Clamp(longitude, -180.0, 180.0);

        float x = (float)(((clampedLon + 180.0) / 360.0) * bounds.Width);
        float y = (float)(((90.0 - clampedLat) / 180.0) * bounds.Height);

        return new PointF(x, y);
    }

    // Converts screen tap/click point into unscaled map coordinates
    public PointF ScreenToWorldPoint(PointF screenPoint)
    {
        float worldX = (screenPoint.X - OffsetX) / Scale;
        float worldY = (screenPoint.Y - OffsetY) / Scale;
        return new PointF(worldX, worldY);
    }

    // Finds the nearest pin within tapRadius pixels of a screen tap/click
    public CountryPin? FindPinAtPoint(PointF screenPoint, RectF bounds, float tapRadius = 18f)
    {
        PointF worldPoint = ScreenToWorldPoint(screenPoint);
        CountryPin? closestPin = null;
        float bestDistance = tapRadius / Scale;

        foreach (CountryPin pin in Pins)
        {
            PointF pinPoint = LatLonToScreen(pin.Latitude, pin.Longitude, bounds);
            float dx = pinPoint.X - worldPoint.X;
            float dy = pinPoint.Y - worldPoint.Y;
            float distance = MathF.Sqrt((dx * dx) + (dy * dy));

            if (distance <= bestDistance)
            {
                bestDistance = distance;
                closestPin = pin;
            }
        }

        return closestPin;
    }
}