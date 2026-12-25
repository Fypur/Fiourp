using Microsoft.Xna.Framework;
using System;

namespace Fiourp
{
    //Straight run of tile borders between solid tiles and empty space, in tile coordinates.
    //Start is always above or to the left of End.
    public struct GridEdge : IEquatable<GridEdge>
    {
        public Point Start;
        public Point End;
        public Direction SolidSide;

        public GridEdge(Point start, Point end, Direction solidSide)
        {
            Start = start;
            End = end;
            SolidSide = solidSide;
        }

        public Vector2 TowardsSolid => SolidSide switch
        {
            Direction.Up => -Vector2.UnitY,
            Direction.Down => Vector2.UnitY,
            Direction.Left => -Vector2.UnitX,
            Direction.Right => Vector2.UnitX,
            _ => throw new Exception("A grid edge's solid side must be Up, Down, Left or Right"),
        };

        //Without this, comparing edges (in List.Contains for example) goes through reflection and is very slow
        public bool Equals(GridEdge other)
            => Start == other.Start && End == other.End && SolidSide == other.SolidSide;
    }
}
