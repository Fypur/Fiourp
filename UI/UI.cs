using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Fiourp
{
    public static class UI
    {
        public static string DefaultFont = "LexendDeca";

        private static readonly RasterizerState clipped = new RasterizerState() { CullMode = CullMode.None, ScissorTestEnable = true };

        //No matrix, as the letters are already at their final size and would be stretched
        public static void Begin()
        {
            Engine.Graphics.GraphicsDevice.ScissorRectangle = Screen.Bounds;
            Drawing.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.PointClamp, null, clipped);
        }

        public static void End()
            => Drawing.End();

        public static void Draw(Rectangle rectangle, Color color)
            => Drawing.Draw(Screen.UIToScreen(rectangle), color);

        public static void DrawText(string text, Vector2 position, float size, Color color, string fontID = null)
            => Drawing.DrawString(text, Screen.UIToScreen(position), color, GetFont(size, fontID));

        public static Vector2 MeasureText(string text, float size, string fontID = null)
            => GetFont(size, fontID).MeasureString(text) / Screen.Scale;

        private static SpriteFontBase GetFont(float size, string fontID)
            => DataManager.Fonts[fontID ?? DefaultFont].GetFont(Math.Max((float)Math.Round(size * Screen.Scale), 1));
    }
}
