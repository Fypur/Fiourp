using Microsoft.Xna.Framework;
using System.Linq;

namespace Fiourp
{
    public class UITheme
    {
        public string Font = DataManager.Fonts.Keys.FirstOrDefault();
        public float TextSize = 32;
        public float LineHeight = 1.5f;

        public Point RowSize = new Point(600, 44);
        public int MinValueGap = 40;

        public Color TextColor = Color.White;
        public Color SelectedColor = Color.Yellow;
        public Color DisabledColor = Color.Gray;

        public virtual Color GetColor(SelectableNode node, bool selected)
        {
            if (!node.Enabled())
                return DisabledColor;

            return selected ? SelectedColor : TextColor;
        }

        public virtual string GetValueText(OptionNode option)
            => option.Value;

        public virtual void RenderLabel(Label label)
            => UI.DrawText(label.Text, label.Area, new Vector2(0.5f), label.Size, TextColor);

        public virtual void RenderButton(Button button, bool selected)
            => UI.DrawText(button.Text, button.Area, new Vector2(button.Centered ? 0.5f : 0, 0.5f), TextSize, GetColor(button, selected));

        public virtual void RenderOption(OptionNode option, bool selected)
        {
            Color color = GetColor(option, selected);
            UI.DrawText(option.Name, option.Area, new Vector2(0, 0.5f), TextSize, color);
            UI.DrawText(GetValueText(option), option.Area, new Vector2(1, 0.5f), GetValueSize(option), color);
        }

        //Where the value can be clicked
        public virtual Rectangle GetValueArea(OptionNode option)
        {
            int width = (int)UI.MeasureText(GetValueText(option), GetValueSize(option)).X;
            return new Rectangle(option.Area.Right - width, option.Area.Y, width, option.Area.Height);
        }

        //Long values are shrunk to not overlap the name
        private float GetValueSize(OptionNode option)
        {
            float maxWidth = option.Area.Width - UI.MeasureText(option.Name, TextSize).X - MinValueGap;
            float width = UI.MeasureText(GetValueText(option), TextSize).X;
            return width <= maxWidth ? TextSize : TextSize * maxWidth / width;
        }
    }
}
