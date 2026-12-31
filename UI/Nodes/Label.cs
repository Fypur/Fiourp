using Microsoft.Xna.Framework;

namespace Fiourp
{
    public class Label : MenuNode
    {
        public readonly string Text;
        public readonly float Size;

        public Label(string text) : this(text, UI.Theme.TextSize) { }

        public Label(string text, float size)
        {
            Text = text;
            Size = size;
        }

        public override Point Measure()
            => new Point((int)UI.MeasureText(Text, Size).X, (int)(Size * UI.Theme.LineHeight));

        public override void Render(MenuNode selected)
            => UI.Theme.RenderLabel(this);
    }
}
