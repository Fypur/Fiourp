using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace Fiourp
{
    public static class UI
    {
        private const float lineSpacing = 1.25f;

        public static UITheme Theme = new UITheme();

        public static float Deltatime { get; private set; }
        public static Menu TopMenu => elements.FindLast((element) => element is Menu) as Menu;

        private static readonly List<UIElement> elements = new(); //Sorted by layer

        private static readonly RasterizerState clipped = new RasterizerState() { CullMode = CullMode.None, ScissorTestEnable = true };

        public static void Add(UIElement element)
        {
            int index = elements.FindIndex((other) => other.Layer > element.Layer);
            elements.Insert(index == -1 ? elements.Count : index, element);
        }

        public static void Remove(UIElement element)
            => elements.Remove(element);

        public static void RemoveAll(UILayer layer)
            => elements.RemoveAll((element) => element.Layer == layer);

        public static T Get<T>(UILayer layer) where T : UIElement
            => elements.Find((element) => element is T && element.Layer == layer) as T;

        public static void Open(Menu menu)
        {
            Add(menu);
            menu.Show();
        }

        public static void Back()
        {
            Menu closed = TopMenu;
            Remove(closed);
            closed.OnClose();
            TopMenu?.Show();
        }

        public static void CloseMenus()
        {
            while (TopMenu is Menu menu)
            {
                Remove(menu);
                menu.OnClose();
            }
        }

        public static void RebuildMenus()
        {
            foreach (UIElement element in elements)
                if (element is Menu menu)
                    menu.Rebuild();
        }

        public static void Update(float deltatime, bool gameStopped)
        {
            Deltatime = deltatime;

#if DEBUG
            UIHotReload.Update();
#endif

            Menu topMenu = TopMenu;
            bool menusBlocked = elements.Exists((element) => element.BlocksMenus);
            foreach (UIElement element in elements.ToArray())
            {
                bool stopped = element.Layer < UILayer.Menus && gameStopped;
                bool inactiveMenu = element is Menu && (element != topMenu || menusBlocked);

                if (!stopped && !inactiveMenu)
                    element.Update();
            }
        }

        public static void Render()
        {
            Engine.Graphics.GraphicsDevice.ScissorRectangle = Screen.Bounds;
            Drawing.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.LinearClamp, null, clipped);

            foreach (UIElement element in elements)
                element.Render();

            Drawing.End();
        }
        
        public static void Draw(Rectangle rectangle, Color color)
            => Drawing.Draw(Screen.UIToScreen(rectangle), color);

        public static void Draw(Texture2D texture, Rectangle rectangle, Color color)
            => Drawing.Draw(texture, Screen.UIToScreen(rectangle), color);

        public static void DrawEdge(Rectangle rectangle, Color color)
            => Drawing.DrawEdge(Screen.UIToScreen(rectangle), 1, color);

        //An alignment of 0 is the left or the top of the area, and 1 the right or the bottom i.e center is (0.5, 0.5)
        public static void DrawText(string text, Rectangle area, Vector2 alignment, float size, Color color, string fontID = null)
        {
            string[] lines = text.Split('\n');
            float lineHeight = size * lineSpacing;
            float y = area.Y + (area.Height - size - lineHeight * (lines.Length - 1)) * alignment.Y;

            foreach (string line in lines)
            {
                float x = area.X + (area.Width - MeasureText(line, size, fontID).X) * alignment.X;
                DrawText(line, new Vector2(x, y), size, color, fontID);
                y += lineHeight;
            }
        }

        public static void DrawText(string text, Vector2 position, float size, Color color, string fontID = null)
            => Drawing.DrawString(text, Screen.UIToScreen(position), color, GetFont(size, fontID));

        public static Vector2 MeasureText(string text, float size, string fontID = null)
            => GetFont(size, fontID).MeasureString(text) / Screen.Scale;

        //Scaled font
        private static SpriteFontBase GetFont(float size, string fontID)
            => DataManager.Fonts[fontID ?? Theme.Font].GetFont(Math.Max((float)Math.Round(size * Screen.Scale), 1));
    }
}
