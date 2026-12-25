using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Fiourp
{
    public class Animation
    {
        public Texture2D[] Frames;
        public string[] FrameTags;
        public float[] Delays;
        public string GoTo;
        public bool IsLoop;
        public int LoopAmount;
        public Slice[] Slices;

        public Animation(AsepriteData data, float[] delays, string goTo, bool isLoop = false, int loopAmount = 1)
        {
            Frames = data.Frames;
            FrameTags = data.FrameTags;
            Slices = data.Slices.ToArray();
            Delays = delays;
            GoTo = goTo;
            IsLoop = isLoop;
            LoopAmount = loopAmount;
        }

        public class Slice
        {
            public string Name;
            public Rectangle Rect;
            public Color Color;

            public Slice(string name, Rectangle rect, Color color)
            {
                Name = name;
                Rect = rect;
                Color = color;
            }
        }
    }
}
