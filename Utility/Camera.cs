using Microsoft.Xna.Framework;
using System;

namespace Fiourp
{
    public class Camera
    {
        public int ViewportWidth;
        public int ViewportHeight;

        private bool needToRecalculateMatrix;
        private bool needToRecalculateInverseMatrix;

        private Vector2 pos;
        public Vector2 Pos
        {
            get => pos;
            set { if (value != pos) { needToRecalculateMatrix = true; pos = value; } }
        }

        private Vector2 scale;
        public Vector2 Scale
        {
            get => scale;
            set { if (value != scale) { needToRecalculateMatrix = true; scale = value; } }
        }


        private float rotation;
        public float Rotation
        {
            get => rotation;
            set { if (value != rotation) { needToRecalculateMatrix = true; rotation = value; } }
        }

        private Matrix view;
        public Matrix ViewMatrix
        {
            get
            {
                if (needToRecalculateMatrix)
                {
                    needToRecalculateMatrix = false;
                    needToRecalculateInverseMatrix = true;
                    //math below is potentially wrong
                    view = Matrix.CreateTranslation(new Vector3(-VectorHelper.Round(pos), 0.0f)) *
                           Matrix.CreateRotationZ(MathHelper.ToRadians(rotation)) *
                           Matrix.CreateScale(new Vector3(scale, 1f)) *
                           Matrix.CreateTranslation(new Vector3(ViewportWidth / 2, ViewportHeight / 2, 0f)); //Whole pixels, or tiles bleed when the size is odd
                }

                return view;
            }
        }

        private Matrix inverseMatrix;
        public Matrix InverseViewMatrix
        {
            get
            {
                if (needToRecalculateMatrix || needToRecalculateInverseMatrix)
                {
                    inverseMatrix = Matrix.Invert(ViewMatrix);
                    needToRecalculateInverseMatrix = false;
                }

                return inverseMatrix;
            }
        }


        public Camera(Vector2 position, float rotation, Vector2 scale, int viewportWidth, int viewportHeight)
        {
            Pos = position;
            Rotation = rotation;
            Scale = scale;
            ViewportWidth = viewportWidth;
            ViewportHeight = viewportHeight;
        }

        public void Refresh()
            => needToRecalculateMatrix = true;

        public Rectangle ViewBounds
        {
            get
            {
                Vector2[] viewCorners = { Vector2.Zero, new Vector2(ViewportWidth, 0), new Vector2(ViewportWidth, ViewportHeight), new Vector2(0, ViewportHeight) };

                Vector2 min = new Vector2(float.PositiveInfinity);
                Vector2 max = new Vector2(float.NegativeInfinity);
                foreach (Vector2 viewCorner in viewCorners)
                {
                    Vector2 worldCorner = ScreenToWorldPosition(viewCorner);
                    min = Vector2.Min(min, worldCorner);
                    max = Vector2.Max(max, worldCorner);
                }

                Point topLeft = new Point((int)Math.Floor(min.X), (int)Math.Floor(min.Y));
                Point bottomRight = new Point((int)Math.Ceiling(max.X), (int)Math.Ceiling(max.Y));
                return new Rectangle(topLeft, bottomRight - topLeft);
            }
        }

        public Vector2 WorldToScreenPosition(Vector2 position)
            => Vector2.Transform(position, ViewMatrix);

        public Vector2 ScreenToWorldPosition(Vector2 position)
            => Vector2.Transform(position, InverseViewMatrix);
    }
}