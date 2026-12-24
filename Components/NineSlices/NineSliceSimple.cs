namespace Fiourp
{
    public class NineSliceSimple : NineSlice
    {
        public Sprite TopRight, TopLeft, BottomRight, BottomLeft, Top, Left, Right, Bottom, Fill;

        protected override Sprite TopLeftTile { get => TopLeft; }
        protected override Sprite TopRightTile { get => TopRight; }
        protected override Sprite BottomRightTile { get => BottomRight; }
        protected override Sprite BottomLeftTile { get => BottomLeft; }
        protected override Sprite TopTile { get => Top; }
        protected override Sprite LeftTile { get => Left; }
        protected override Sprite RightTile { get => Right; }
        protected override Sprite BottomTile { get => Bottom; }
        protected override Sprite FillTile { get => Fill; }

        public NineSliceSimple(Sprite topLeft, Sprite topRight, Sprite bottomLeft, Sprite bottomRight,
            Sprite top, Sprite left, Sprite right, Sprite bottom, Sprite fill, bool repeat)
        {
            TopLeft = topLeft;
            TopRight = topRight;
            BottomLeft = bottomLeft;
            BottomRight = bottomRight;
            Top = top;
            Left = left;
            Right = right;
            Bottom = bottom;
            Fill = fill;

            Repeat = repeat;
        }
    }
}
