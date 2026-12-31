using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Fiourp
{
    public class Row : MenuNode
    {
        public int Gap;

        private readonly MenuNode[] children;
        public override IReadOnlyList<MenuNode> Children => children;

        public Row(params MenuNode[] children)
        {
            this.children = children;
        }

        public override Point Measure()
        {
            Point size = new Point(Gap * (children.Length - 1), 0);

            foreach (MenuNode child in children)
            {
                Point childSize = child.Measure();
                size.X += childSize.X;
                size.Y = Math.Max(size.Y, childSize.Y);
            }

            return size;
        }

        public override void Arrange(Rectangle area)
        {
            base.Arrange(area);

            int x = Area.X;
            foreach (MenuNode child in children)
            {
                Point size = child.Measure();
                child.Arrange(new Rectangle(x, Area.Center.Y - size.Y / 2, size.X, size.Y));
                x += size.X + Gap;
            }
        }

        public override void Render(MenuNode selected)
        {
            foreach (MenuNode child in children)
                child.Render(selected);
        }
    }
}
