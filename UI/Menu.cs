using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Fiourp
{
    public abstract class Menu : UIElement
    {
        public override UILayer Layer => UILayer.Menus;

        protected virtual bool CanGoBack => true;

        protected float ShownTime { get; private set; }

        private MenuNode root;
        private List<SelectableNode> selectables = new();
        private SelectableNode selected;

        protected abstract MenuNode Build();

        public virtual void OnClose() { }
        protected virtual void RenderBackground() { }

        protected virtual Point GetPosition(Point size)
            => new Point((Screen.UIWidth - size.X) / 2, (Screen.UIHeight - size.Y) / 2);

        //To animate the children of the root, without changing the layout
        protected virtual Vector2 GetOffset(int index, int count)
            => Vector2.Zero;

        public void Show()
        {
            if (root == null)
                Rebuild();

            ShownTime = 0;
            Arrange();
        }

        public void Rebuild()
        {
            int index = Math.Max(selectables.IndexOf(selected), 0);

            root = Build();
            selectables.Clear();
            foreach (MenuNode node in root.Flatten())
                if (node is SelectableNode selectable)
                    selectables.Add(selectable);

            selected = selectables[Math.Min(index, selectables.Count - 1)];
        }

        public override void Update()
        {
            ShownTime += UI.Deltatime;

            foreach (MenuNode node in root.Flatten())
                node.Update();

            Arrange();

            if (!selected.Enabled())
                Navigate(Direction.Down);

            if (selected.HandleInput())
                return;

            if (Input.UIUp.IsAnyDown())
                Navigate(Direction.Up);
            else if (Input.UIDown.IsAnyDown())
                Navigate(Direction.Down);
            else if (Input.UILeft.IsAnyDown())
                Navigate(Direction.Left);
            else if (Input.UIRight.IsAnyDown())
                Navigate(Direction.Right);
            else if (CanGoBack && Input.UIActionBack.IsAnyDown())
                UI.Back();
            else
                UpdateMouse();
        }

        public override void Render()
        {
            RenderBackground();

            if (UI.TopMenu != this)
                return;

            root.Render(selected);

            if (Debug.DebugMode)
                foreach (MenuNode node in root.Flatten())
                    UI.DrawEdge(node.Area, Color.Cyan);
        }

        private void Arrange(bool withOffsets = true)
        {
            for (int i = 0; i < root.Children.Count; i++)
                root.Children[i].Offset = withOffsets ? GetOffset(i, root.Children.Count) : Vector2.Zero;

            Point size = root.Measure();
            root.Arrange(new Rectangle(GetPosition(size), size));
        }

        private void Navigate(Direction direction)
        {
            Arrange(false); //Nodes that are still sliding would be missed
            selected = FindNext(selected, direction);
            Arrange();
        }

        protected virtual SelectableNode FindNext(SelectableNode from, Direction direction)
        {
            SelectableNode next = FindClosest(from, direction);
            if (next != null)
                return next;

            //Wraps around, by going as far as possible the other way
            SelectableNode furthest = from;
            while (FindClosest(furthest, Opposite(direction)) is SelectableNode further)
                furthest = further;

            return furthest;
        }

        private SelectableNode FindClosest(SelectableNode from, Direction direction)
        {
            SelectableNode closest = null;
            int closestDistance = int.MaxValue;
            bool horizontal = direction is Direction.Left or Direction.Right;

            foreach (SelectableNode node in selectables)
            {
                if (node == from || !node.Enabled() || (horizontal && !IsOnSameLine(from, node)))
                    continue;

                int gap = GetGap(from, node, direction);
                int distance = gap * Screen.UIWidth + GetMisalignment(from, node, direction); //The alignment only matters between nodes with the same gap

                if (gap >= 0 && distance < closestDistance)
                {
                    closest = node;
                    closestDistance = distance;
                }
            }

            return closest;
        }

        private static Direction Opposite(Direction direction)
            => direction switch
            {
                Direction.Up => Direction.Down,
                Direction.Down => Direction.Up,
                Direction.Left => Direction.Right,
                _ => Direction.Left,
            };

        private static bool IsOnSameLine(MenuNode a, MenuNode b)
            => a.Area.Top < b.Area.Bottom && b.Area.Top < a.Area.Bottom;

        private static int GetGap(MenuNode from, MenuNode to, Direction direction)
            => direction switch
            {
                Direction.Up => from.Area.Top - to.Area.Bottom,
                Direction.Down => to.Area.Top - from.Area.Bottom,
                Direction.Left => from.Area.Left - to.Area.Right,
                _ => to.Area.Left - from.Area.Right,
            };

        private static int GetMisalignment(MenuNode from, MenuNode to, Direction direction)
        {
            Point difference = to.Area.Center - from.Area.Center;
            return Math.Abs(direction is Direction.Up or Direction.Down ? difference.X : difference.Y);
        }

        private void UpdateMouse()
        {
            Vector2 mousePos = Input.UIMousePos;
            bool clicked = Input.GetMouseButtonDown(MouseButton.Left);

            SelectableNode hovered = selectables.Find((node) => node.Enabled() && node.Area.Contains(mousePos));
            if (hovered == null)
                return;

            if (Input.MouseMoved || clicked)
                selected = hovered;

            if (clicked)
                hovered.OnClick(mousePos);
        }
    }
}
