using Microsoft.Maui.Graphics;
using AtlasFlow.Models;
using AtlasFlow.Pins;

namespace AtlasFlow.Drawables
{
    //This method will draw an interactiv world map, grid and country pin on a graphic view
    public class AtlasFlow : IDrawable
    {
        //display all country pins on the map
        public List<CountryPin> Pins { get; set; } = new List<CountryPin>();

        //country code if user selected it, if no its null
        public string? SelectCountryCode { get; set; }

        //zoom multipier 1.0f zoomed into 1x and 2.0f zoomed to 2x
        public float Scale { get; set; } = 1.0f;

        //horizontal pan offset in pixels
        public float OffSetX { get; set; } = 0f;

        //vertical pan offset in pixels
        public float OffSetY { get; set; } = 0f;

        //called automatically by MAUI whenever the GraphicsView needs to redraw
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            //fill background with a dark ocean color for it
            canvas.FillColor = Color.FromArgb("#0F172A");
            canvas.FillRectangle(dirtyRect);

            //save current canvas state before applying pan and zoom
            canvas.SaveState();
            canvas.Translate(OffSetX, OffSetY);
            canvas.Scale(Scale, Scale);

            //draw subtle latitude and longitude grid lines
            DrawGrid(canvas, dirtyRect);

            //draw each country pin on top of the map
            foreach (CountryPin pin in Pins)
            {
                //convert real world lattitude and longitude into canvas pixels coordinates
                PointF screenPoint = LatLonToScreen(pin.Latitude, pin.Longitude, dirtyRect);

                //check if the current pin selected now
                bool isSelected = !string.IsNullOrWhiteSpace(SelectCountryCode)
                    && string.Equals(pin.Code, SelectCountryCode, StringComparison.OrdinalIgnoreCase);

                //highlight selected pin in cyan and keep other pins green
                canvas.FillColor = isSelected ? Color.FromArgb("#38BDF8") : Color.FromArgb("22C55E");

                //keep pin size consistent on screen even when the user zooms in
                float radius = (isSelected ? 7f : 4.5f) / Scale;
                canvas.FillCircle(screenPoint.X, screenPoint.Y, radius);

                //draw a subtle border ring around the selected pin so it stands out clearly
                if(isSelected)
                {
                    canvas.StrokeColor = Colors.White;
                    canvas.StrokeSize = 2f / Scale;
                    canvas.DrawCircle(screenPoint.X, screenPoint.Y, radius + (2f / Scale));
                }
            }
            canvas.RestoreState();
        }

        //draws horizontal (latitude) and vertical (longitude) reference lines
        private void DrawGrid(ICanvas canvas, RectF bounds)
        {
            canvas.StrokeColor = Color.FromArgb("#1E293B");
            canvas.StrokeSize = 1f / Scale;

            //horizontal latitude lines
            for(int row = 1; row < 6; row++)
            {
                float y = bounds.Height * (row / 6f);
                canvas.DrawLine(0, y, bounds.Width, y);
            }

            //vertical longitude lines 
            for(int col = 1; col < 12; col++)
            {
                float x = bounds.Width * (col / 12f);
                canvas.DrawLine(x, 0, x, bounds.Height);
            }
        }

        //converts latitude and longitude t ox and y coordinates for canvas 
        public static PointF LatLonToScreen(double latitude, double longitude, RectF bounds)
        {
            //clamp values so coordinates stay within valid world bounds
            double clampedLat = Math.Clamp(latitude, -90.0, 90.0);
            double clampedLon = Math.Clamp(longitude, -180.0, 180.0);

            float x = (float)(((clampedLon + 180) / 360) * bounds.Width);
            float y = (float)(((90 - clampedLat) / 180) * bounds.Height);

            return new Point(x, y);
        }

        //converts a screen tap or click point back to unscaled map coordinates
        public PointF ScreenToWorldPoint(PointF screenPoint)
        {
            float worldX = (screenPoint.X - OffSetX) / Scale;
            float worldY = (screenPoint.Y - OffSetY) / Scale;
            return new PointF(worldX, worldY);
        }

        //find closes pin within tapRadius pixels of a screen tap or click or null if it is nothing close to the tap
        public CountryPin? FindPinAtPoint(PointF screenPoint, RectF bounds, float tapRadius = 18f)
        {
            PointF worldPoint = ScreenToWorldPoint(screenPoint);
            CountryPin? closestPin = null;
            float bestDistance = tapRadius / Scale;

            foreach(CountryPin pin in Pins)
            {
                PointF pinPoint = LatLonToScreen(pin.Latitude, pin.Longitude, bounds);
                float dx = pinPoint.X - worldPoint.X;
                float dy = pinPoint.Y - worldPoint.Y;
                float distance = MathF.Sqrt((dx * dx) + (dy * dy));

                if(distance <= bestDistance)
                {
                    bestDistance = distance;
                    closestPin = pin;
                }
            }
            return closestPin;
        }
    }
}
