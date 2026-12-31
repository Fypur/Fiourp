using Microsoft.Xna.Framework;
using System;

namespace Fiourp
{
    public static class Screen
    {
        public const int UIWidth = 1280;
        public const int UIHeight = 720;
        public static Vector2 UISize => new Vector2(UIWidth, UIHeight);

        public static float Scale => Math.Min(Engine.ScreenSize.X / UIWidth, Engine.ScreenSize.Y / UIHeight);

        //black bars
        public static Vector2 Offset => (Engine.ScreenSize - UISize * Scale) / 2;

        public static Rectangle Bounds => UIToScreen(new Rectangle(0, 0, UIWidth, UIHeight));

        //Rounded, or the text gets distorted
        public static Vector2 UIToScreen(Vector2 position)
            => VectorHelper.Round(Offset + position * Scale);

        //Rounding the corners and not the size, so that rectangles that touch still do
        public static Rectangle UIToScreen(Rectangle rectangle)
        {
            Point topLeft = UIToScreen(rectangle.Location.ToVector2()).ToPoint();
            Point bottomRight = UIToScreen((rectangle.Location + rectangle.Size).ToVector2()).ToPoint();
            return new Rectangle(topLeft, bottomRight - topLeft);
        }

        public static Vector2 ScreenToUI(Vector2 position)
            => (position - Offset) / Scale;

        public static Vector2 WorldToUI(Vector2 position)
            => Engine.Cam.WorldToScreenPosition(position) / new Vector2(Engine.Cam.ViewportWidth, Engine.Cam.ViewportHeight) * UISize;

        public static Vector2 UIToWorld(Vector2 position)
            => Engine.Cam.ScreenToWorldPosition(position / UISize * new Vector2(Engine.Cam.ViewportWidth, Engine.Cam.ViewportHeight));
    }
}
