using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Fiourp
{
    public class Column : MenuNode
    {
        public int Gap;

        private readonly MenuNode[] children;
        public override IReadOnlyList<MenuNode> Children => children;

        public Column(params MenuNode[] children)
        {
            this.children = children;
        }

        public override Point Measure()
        {
            Point size = new Point(0, Gap * (children.Length - 1));

            foreach (MenuNode child in children)
            {
                Point childSize = child.Measure();
                size.X = Math.Max(size.X, childSize.X);
                size.Y += childSize.Y;
            }

            return size;
        }

        public override void Arrange(Rectangle area)
        {
            base.Arrange(area);

            int y = Area.Y;
            foreach (MenuNode child in children)
            {
                Point size = child.Measure();
                child.Arrange(new Rectangle(Area.Center.X - size.X / 2, y, size.X, size.Y));
                y += size.Y + Gap;
            }
        }

        public override void Render(MenuNode selected)
        {
            foreach (MenuNode child in children)
                child.Render(selected);
        }
    }
}
