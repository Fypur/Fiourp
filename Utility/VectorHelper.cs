using Microsoft.Xna.Framework;
using System;

namespace Fiourp
{
    public static class VectorHelper
    {
        public static float ToAngleRad(this Vector2 vector)
            => (float)Math.Atan2(vector.Y, vector.X);

        public static float ToAngleDegrees(this Vector2 vector)
            => MathHelper.ToDegrees((float)Math.Atan2(vector.Y, vector.X));

        //3 Different methods
        /*public static float GetAngle(Vector2 from, Vector2 to)
            => GetAngle(from) - GetAngle(to);
            => (float)Math.Acos(Vector2.Dot(from, to) / (from.Length() * to.Length()) % Math.PI);
            => (float)Math.Atan2(from.X * to.Y - from.Y * to.X, Vector2.Dot(from, to));
        */

        public static Vector2 OnlyX(this Vector2 vector)
            => new Vector2(vector.X, 0);

        public static Vector2 OnlyY(this Vector2 vector)
            => new Vector2(0, vector.Y);

        //Between -Pi and Pi, positive is clockwise on screen
        public static float GetAngle(Vector2 from, Vector2 to)
            => (float)Math.Atan2(Cross(from, to), Vector2.Dot(from, to));

        //Positive when turning from a to b is clockwise on screen
        public static float Cross(Vector2 a, Vector2 b)
            => a.X * b.Y - a.Y * b.X;

        public static Vector2 Floor(Vector2 value)
            => new Vector2((float)Math.Floor(value.X), (float)Math.Floor(value.Y));

        public static Vector2 Abs(Vector2 vector)
            => new Vector2(Math.Abs(vector.X), Math.Abs(vector.Y));

        /// <summary>
        /// Projection of vector a on vector b
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static Vector2 Projection(Vector2 a, Vector2 b)
            => Vector2.Dot(a, b) * b / b.LengthSquared();

        public static Vector2 ClosestOnSegment(Vector2 point, Vector2 segmentPoint, Vector2 segmentPoint2)
        {
            Vector2 v = segmentPoint2 - segmentPoint;
            return segmentPoint + v * MathHelper.Clamp(Vector2.Dot(point - segmentPoint, v) / v.LengthSquared(), 0f, 1f);
        }

        public static Vector2 ClipBetween(Vector2 bound1, Vector2 bound2, Vector2 bounded)
        {
            float scal = Vector2.Dot(bound2 - bound1, bounded - bound1) / (bound2 - bound1).LengthSquared();
            Vector2 projn = VectorHelper.Projection(bounded - bound1, VectorHelper.Normal(bound2 - bound1));
            if (scal <= 0)
                return projn + bound1;
            else if (scal >= 1)
                return projn + bound2;
            return bounded;
        }

        public static Vector2 AngleToVector(float angleDeg)
            => new Vector2((float)Math.Cos(MathHelper.ToRadians(angleDeg)), (float)Math.Sin(MathHelper.ToRadians(angleDeg)));

        public static Vector2 AngleToVectorRad(float angleRad)
            => new Vector2((float)Math.Cos(angleRad), (float)Math.Sin(angleRad));

        public static Vector2 VectorBetween(this Random random, Vector2 a, Vector2 b)
        {
            float X;
            float Y;

            if (a.X < b.X)
                X = (float)(random.NextDouble() * (b.X - a.X) + a.X);
            else
                X = (float)(random.NextDouble() * (a.X - b.X) + b.X);

            if (a.Y < b.Y)
                Y = (float)(random.NextDouble() * (b.Y - a.Y) + a.Y);
            else
                Y = (float)(random.NextDouble() * (a.Y - b.Y) + b.Y);

            return new Vector2(X, Y);
        }

        public static Vector2 Normalized(this Vector2 vector)
            => Vector2.Normalize(vector);

        public static Vector2 Pow(Vector2 vector, float power)
            => new Vector2((float)Math.Pow(vector.X, power), (float)Math.Pow(vector.Y, power));

        public static Vector2 Round(Vector2 value)
            => new Vector2((float)Math.Round(value.X), (float)Math.Round(value.Y));

        public static Vector2 Round(Vector2 value, int digits)
            => new Vector2((float)Math.Round(value.X, digits), (float)Math.Round(value.Y, digits));

        /// <summary>
        /// Rotate a Vector Anti Clockwise for angleRad radiants
        /// </summary>
        /// <param name="vector"></param>
        /// <param name="angleRad"></param>
        /// <returns></returns>
        public static Vector2 Rotate(Vector2 vector, float angleRad)
        {
            float length = vector.Length();
            float angle = vector.ToAngleRad();
            return new Vector2((float)(length * Math.Cos(angle + angleRad)), (float)(length * Math.Sin(angle + angleRad)));
        }

        public static Vector2 RotateDeg(Vector2 vector, float angleDeg)
            => Rotate(vector, MathHelper.ToRadians(angleDeg));

        public static Vector2 RotateAround(Vector2 vector, Vector2 pivotPoint, float angleRad)
            => Rotate(vector - pivotPoint, angleRad) + pivotPoint;

        public static Vector2 Normal(Vector2 v)
            => new Vector2(-v.Y, v.X);

        public static Vector2 Normal2(Vector2 v)
            => new Vector2(v.Y, -v.X);

        public static Vector2[] ToPoints(this Rectangle rectangle)
            => new Vector2[4]
            {
                rectangle.Location.ToVector2(),
                rectangle.Location.ToVector2() + new Vector2(rectangle.Width, 0),
                rectangle.Location.ToVector2() + new Vector2(rectangle.Width, rectangle.Height),
                rectangle.Location.ToVector2() + new Vector2(0, rectangle.Height)
            };

        public static FMOD.VECTOR ToFMODVector(this Vector2 vector)
            => new FMOD.VECTOR() { x = vector.X, y = vector.Y };
    }
}
