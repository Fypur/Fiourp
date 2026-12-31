using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Fiourp
{
    public static class Options
    {
        private const int baseWidth = 320;
        private const int baseHeight = 180;
        private static DisplayMode Display => Engine.Graphics.GraphicsDevice.Adapter.CurrentDisplayMode;

        public static int Size { get; private set; } = 4;
        public static int MaxSize => Math.Max(Math.Min(Display.Width / baseWidth, Display.Height / baseHeight), 1);
        public static bool IsFullScreen => Engine.Graphics.IsFullScreen;

        public static void SetSize(int size)
        {
            Size = Math.Clamp(size, 1, MaxSize);

            if (!IsFullScreen)
                ApplyWindow(baseWidth * Size, baseHeight * Size, false);
        }

        public static void SetFullScreen(bool fullScreen)
        {
            if (fullScreen == IsFullScreen)
                return;

            if (fullScreen)
                ApplyWindow(Display.Width, Display.Height, true);
            else
                ApplyWindow(baseWidth * Size, baseHeight * Size, false);
        }

        private static void ApplyWindow(int width, int height, bool fullScreen)
        {
            GraphicsDeviceManager graphics = Engine.Graphics;
            graphics.HardwareModeSwitch = false; //Borderless
            graphics.PreferredBackBufferWidth = width;
            graphics.PreferredBackBufferHeight = height;
            graphics.IsFullScreen = fullScreen;
            graphics.ApplyChanges();
        }
    }
}
