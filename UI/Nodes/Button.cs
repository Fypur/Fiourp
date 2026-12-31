using Microsoft.Xna.Framework;
using System;

namespace Fiourp
{
    public class Button : SelectableNode
    {
        public readonly string Text;
        public bool Centered = true;

        private readonly Action onPressed;

        public Button(string text, Action onPressed)
        {
            Text = text;
            this.onPressed = onPressed;
        }

        public override bool HandleInput()
        {
            if (!Input.UIAction1.IsAnyDown())
                return false;

            onPressed();
            return true;
        }

        public override void OnClick(Vector2 mousePos)
            => onPressed();

        public override void Render(MenuNode selected)
            => UI.Theme.RenderButton(this, selected == this);
    }
}
