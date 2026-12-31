using Microsoft.Xna.Framework;
using System;

namespace Fiourp
{
    public class Slider : OptionNode
    {
        public Func<int, string> Format = (value) => value.ToString();

        private readonly int min;
        private readonly int max;
        private readonly Func<int> get;
        private readonly Action<int> set;

        public override string Value => Format(get());

        public Slider(string name, int min, int max, Func<int> get, Action<int> set) : base(name)
        {
            this.min = min;
            this.max = max;
            this.get = get;
            this.set = set;
        }

        public override bool HandleInput()
        {
            if (Input.UILeft.IsAnyDown())
                Decrease();
            else if (Input.UIRight.IsAnyDown())
                Increase();
            else
                return false;

            return true;
        }

        public override void OnClick(Vector2 mousePos)
        {
            Rectangle valueArea = UI.Theme.GetValueArea(this);
            if (!valueArea.Contains(mousePos))
                return;

            if (mousePos.X < valueArea.Center.X)
                Decrease();
            else
                Increase();
        }

        private void Decrease()
        {
            if (get() > min)
                set(get() - 1);
        }

        private void Increase()
        {
            if (get() < max)
                set(get() + 1);
        }
    }
}
