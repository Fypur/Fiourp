using Microsoft.Xna.Framework;
using System;

namespace Fiourp
{
    public abstract class SelectableNode : MenuNode
    {
        public Point Size = UI.Theme.RowSize;
        public Func<bool> Enabled = () => true;

        public override Point Measure()
            => Size;

        //Returns whether the input was used, in which case the menu ignores it
        public abstract bool HandleInput();
        public abstract void OnClick(Vector2 mousePos);
    }
}
