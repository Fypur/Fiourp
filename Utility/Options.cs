using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Fiourp
{
    public static class Options
    {
        private const int baseWidth = 320;
        private const int baseHeight = 180;

        public static int Size { get; private set; } = 4;
        public static bool IsFullScreen => Engine.Graphics.IsFullScreen;

        public static void SetSize(int size)
        {
            Size = size;

            if (!IsFullScreen)
                ApplyWindow(baseWidth * Size, baseHeight * Size, false);
        }

        public static void SetFullScreen(bool fullScreen)
        {
            if (fullScreen == IsFullScreen)
                return;

            DisplayMode display = Engine.Graphics.GraphicsDevice.Adapter.CurrentDisplayMode;

            if (fullScreen)
                ApplyWindow(display.Width, display.Height, true);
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
