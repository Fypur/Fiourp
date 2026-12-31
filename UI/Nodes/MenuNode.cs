using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Fiourp
{
    public abstract class MenuNode
    {
        public Rectangle Area { get; private set; }
        public Vector2 Offset;

        public virtual IReadOnlyList<MenuNode> Children => new MenuNode[0];

        public abstract Point Measure();

        public virtual void Arrange(Rectangle area)
        {
            area.Offset(Offset);
            Area = area;
        }

        public virtual void Update() { }
        public abstract void Render(MenuNode selected);

        public IEnumerable<MenuNode> Flatten()
        {
            yield return this;

            foreach (MenuNode child in Children)
                foreach (MenuNode node in child.Flatten())
                    yield return node;
        }
    }
}
