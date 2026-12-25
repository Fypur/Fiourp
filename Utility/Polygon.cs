using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Fiourp
{
    public static class Polygon
    {
        public static bool IsPointInPolygon(Vector2[] polygon, Vector2 point)
        {
            float MinX = float.PositiveInfinity, MinY = float.PositiveInfinity, MaxX = float.NegativeInfinity, MaxY = float.NegativeInfinity;
            foreach (Vector2 p in polygon)
            {
                if (p.X < MinX)
                    MinX = p.X;
                if (p.X > MaxX)
                    MaxX = p.X;
                if (p.Y < MinY)
                    MinY = p.Y;
                if (p.Y > MaxY)
                    MaxY = p.Y;
            }

            if (point.X < MinX || point.X > MaxX || point.Y < MinY || point.Y > MaxY)
                return false;

            int I = 0;
            int J = polygon.Length - 1;
            bool IsMatch = false;

            for (; I < polygon.Length; J = I++)
            {
                //When the position is right on a point, count it as a match.
                if (polygon[I].X == point.X && polygon[I].Y == point.Y)
                    return true;
                if (polygon[J].X == point.X && polygon[J].Y == point.Y)
                    return true;

                //When the position is on a horizontal or vertical line, count it as a match.
                if (polygon[I].X == polygon[J].X && point.X == polygon[I].X && point.Y >= Math.Min(polygon[I].Y, polygon[J].Y) && point.Y <= Math.Max(polygon[I].Y, polygon[J].Y))
                    return true;
                if (polygon[I].Y == polygon[J].Y && point.Y == polygon[I].Y && point.X >= Math.Min(polygon[I].X, polygon[J].X) && point.X <= Math.Max(polygon[I].X, polygon[J].X))
                    return true;

                if (((polygon[I].Y > point.Y) != (polygon[J].Y > point.Y)) && (point.X < (polygon[J].X - polygon[I].X) * (point.Y - polygon[I].Y) / (polygon[J].Y - polygon[I].Y) + polygon[I].X))
                    IsMatch = !IsMatch;
            }

            return IsMatch;
        }

        public static PolygonPoint[] GetCircleVisibilityPolygon(Vector2 middle, float radius, GridCollider grid)
        {
            List<Vector2[]> walls = new List<Vector2[]>();
            foreach (GridEdge edge in grid.GetEdgesNear(middle, radius))
            {
                Vector2 edgeStart = grid.ParentEntity.Pos + edge.Start.ToVector2() * grid.GridSize;
                Vector2 edgeEnd = grid.ParentEntity.Pos + edge.End.ToVector2() * grid.GridSize;

                Vector2 closestPointOnWall = VectorHelper.ClosestOnSegment(middle, edgeStart, edgeEnd);
                bool outsideCircle = Vector2.DistanceSquared(middle, closestPointOnWall) > radius * radius;

                //A wall seen from its solid side is always hidden behind another wall
                bool seenFromBehind = Vector2.Dot(edgeStart - middle, edge.TowardsSolid) < 0;

                if (!outsideCircle && !seenFromBehind)
                    walls.Add(new Vector2[] { edgeStart, edgeEnd });
            }

            //The outline can only change direction where a wall ends or where a wall crosses the circle
            HashSet<float> angles = new HashSet<float>();
            foreach (Vector2[] wall in walls)
            {
                foreach (Vector2 wallEnd in wall)
                    if (Vector2.DistanceSquared(middle, wallEnd) < radius * radius)
                        angles.Add((wallEnd - middle).ToAngleRad());

                foreach (Vector2 crossing in Collision.LineCircleIntersection(wall[0], wall[1], middle, radius))
                    angles.Add((crossing - middle).ToAngleRad());
            }

            //Rays are cast slightly before and after every angle, never exactly at it: a ray exactly at a corner can slip between the two walls ending there.
            //One ray stops on the wall next to the corner, the other sees past it, so both points at the corner's angle come out in the right order.
            //The point on the wall is at most 0.05 px from the real corner on a 500 px circle
            const float rayAngleOffset = 0.0001f;

            List<PolygonPoint> points = new List<PolygonPoint>();
            foreach (float angle in angles)
                foreach (float offset in new float[] { -rayAngleOffset, rayAngleOffset })
                {
                    float rayAngle = MathHelper.WrapAngle(angle + offset);
                    float rayLength = CastRay(middle, rayAngle, radius, walls);

                    PolygonPoint point = new PolygonPoint(middle + VectorHelper.AngleToVectorRad(rayAngle) * rayLength, rayAngle);
                    point.OnCircle = rayLength >= radius;
                    points.Add(point);
                }

            points.Sort((point1, point2) => point1.Angle.CompareTo(point2.Angle));
            return points.ToArray();
        }

        //How far the ray goes before hitting a wall, or the radius if it doesn't hit any before
        private static float CastRay(Vector2 middle, float angle, float radius, List<Vector2[]> walls)
        {
            Vector2 rayDirection = VectorHelper.AngleToVectorRad(angle);
            float closestHit = radius;

            foreach (Vector2[] wall in walls)
            {
                Vector2 wallDirection = wall[1] - wall[0];

                //Zero only when the ray and the wall are parallel, the rays on each side of the wall's ends see it instead
                float denominator = VectorHelper.Cross(rayDirection, wallDirection);
                if (denominator == 0)
                    continue;

                Vector2 middleToWallStart = wall[0] - middle;
                float distanceOnRay = VectorHelper.Cross(middleToWallStart, wallDirection) / denominator;
                float positionOnWall = VectorHelper.Cross(middleToWallStart, rayDirection) / denominator;

                bool hitsWall = distanceOnRay >= 0 && positionOnWall >= 0 && positionOnWall <= 1;
                if (hitsWall && distanceOnRay < closestHit)
                    closestHit = distanceOnRay;
            }

            return closestHit;
        }

        public static void DrawCirclePolygon(PolygonPoint[] polygon, Vector2 circleCenter, float circleRadius, Color color, float theta = 0.01f)
        {
            if (polygon.Length == 0)
            {
                Drawing.DrawCircleEdge(circleCenter, circleRadius, theta, color, 1);
                return;
            }

            for (int i = 0; i < polygon.Length; i++)
            {
                PolygonPoint point = polygon[i];
                PolygonPoint next = polygon[(i + 1) % polygon.Length];

                //Both points on the circle means nothing is in between: the outline follows the circle
                bool arcToNext = point.OnCircle && next.OnCircle;

                if (Debug.DebugMode)
                    Drawing.DrawLine(point.Position, next.Position, arcToNext ? new Color(Color.Yellow, 130) : new Color(Color.Green, 130));
                else if (arcToNext)
                    Drawing.DrawArc(circleCenter, circleRadius, point.Angle, next.Angle, theta, color, 1);
                else
                    Drawing.DrawLine(point.Position, next.Position, color);
            }
        }
    }

    public class PolygonPoint
    {
        public Vector2 Position;

        //Around the circle's center
        public float Angle;
        public bool OnCircle;

        public PolygonPoint(Vector2 position, float angle)
        {
            Position = position;
            Angle = angle;
        }
    }
}
