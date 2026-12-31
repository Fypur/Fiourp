using Microsoft.Xna.Framework;
using System;

namespace Fiourp
{
    public class Toggle : OptionNode
    {
        private readonly Func<bool> get;
        private readonly Action<bool> set;

        public override string Value => get() ? "On" : "Off";

        public Toggle(string name, Func<bool> get, Action<bool> set) : base(name)
        {
            this.get = get;
            this.set = set;
        }

        public override bool HandleInput()
        {
            if (!Input.UILeft.IsAnyDown() && !Input.UIRight.IsAnyDown() && !Input.UIAction1.IsAnyDown())
                return false;

            set(!get());
            return true;
        }

        public override void OnClick(Vector2 mousePos)
            => set(!get());
    }
}
