using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace Fiourp
{
    public static class Lighting
    {
        public const int LightsTargetSize = 4096;
        public const int MaxLightSize = 512;
        private const int numLightsPerRow = LightsTargetSize / MaxLightSize;

        private static Light[] lights = new Light[LightsTargetSize / MaxLightSize * LightsTargetSize / MaxLightSize];
        private static int lightNum;

        public static void DrawLight(Light light)
        {
            if (light.OverSize())
                throw new Exception("Light's Size is over the maximum size");

            bool lightOnScreen = Collision.RectCircle(Engine.Cam.ViewBounds, light.WorldPosition, light.Reach);
            if (!lightOnScreen)
                return;

            if (lightNum + 1 > lights.Length)
                throw new Exception("Too much lights drawn at the same time");

            light.RenderTargetPosition = new Vector2(MaxLightSize * (lightNum % numLightsPerRow), MaxLightSize * (lightNum / numLightsPerRow));

            lights[lightNum] = light;
            lightNum++;
        }

        public static void FlushLights(GridCollider grid)
        {
            int chunkWidth = grid.ChunkSize * grid.TileWidth;
            int chunkHeight = grid.ChunkSize * grid.TileHeight;

            for (int i = 0; i < lightNum; i++)
            {
                Light light = lights[i];

                light.DrawRenderTarget();

                if (!light.CollideWithWalls)
                    continue;

                Vector2 lightPositionInGrid = light.WorldPosition - grid.ParentEntity.Pos;
                int firstChunkX = Math.Max(0, (int)Math.Floor((lightPositionInGrid.X - light.Reach) / chunkWidth));
                int lastChunkX = Math.Min(grid.ChunksEdge.GetLength(1) - 1, (int)Math.Floor((lightPositionInGrid.X + light.Reach) / chunkWidth));
                int firstChunkY = Math.Max(0, (int)Math.Floor((lightPositionInGrid.Y - light.Reach) / chunkHeight));
                int lastChunkY = Math.Min(grid.ChunksEdge.GetLength(0) - 1, (int)Math.Floor((lightPositionInGrid.Y + light.Reach) / chunkHeight));

                for (int y = firstChunkY; y <= lastChunkY; y++)
                    for (int x = firstChunkX; x <= lastChunkX; x++)
                        foreach (GridEdge edge in grid.ChunksEdge[y, x])
                            CastEdgeShadow(light, edge, grid);
            }
        }

        //Shadows are computed in the light's cell of the render target, where the light is always at the center
        private static readonly Vector2 lightPositionInCell = new Vector2(MaxLightSize / 2);
        private static readonly Vector2[] cellCorners = { Vector2.Zero, new Vector2(MaxLightSize, 0), new Vector2(MaxLightSize), new Vector2(0, MaxLightSize) };

        //Closer than this, float precision can't tell which side of the edge the light is on
        private const float LightOnEdgeLineTolerance = 0.01f;

        private static void CastEdgeShadow(Light light, GridEdge edge, GridCollider grid)
        {
            Vector2 worldToCell = lightPositionInCell - light.WorldPosition;
            Vector2 edgeStart = grid.ParentEntity.Pos + edge.Start.ToVector2() * grid.GridSize + worldToCell;
            Vector2 edgeEnd = grid.ParentEntity.Pos + edge.End.ToVector2() * grid.GridSize + worldToCell;

            float lightDistanceInFrontOfEdge = Vector2.Dot(edgeStart - lightPositionInCell, edge.TowardsSolid);
            bool lightBehindEdge = lightDistanceInFrontOfEdge < -LightOnEdgeLineTolerance;
            if (lightBehindEdge)
                return;

            Vector2 closestPointOnEdge = VectorHelper.ClosestOnSegment(lightPositionInCell, edgeStart, edgeEnd);
            float lightToEdgeDistance = Vector2.Distance(lightPositionInCell, closestPointOnEdge);
            if (lightToEdgeDistance > light.Reach)
                return;

            //Grid edges are horizontal or vertical, so once we know the edge reaches the light, clamping cuts it at the cell border
            edgeStart = Vector2.Clamp(edgeStart, Vector2.Zero, new Vector2(MaxLightSize));
            edgeEnd = Vector2.Clamp(edgeEnd, Vector2.Zero, new Vector2(MaxLightSize));

            Vector2 lightToEdgeStart = edgeStart - lightPositionInCell;
            Vector2 lightToEdgeEnd = edgeEnd - lightPositionInCell;

            //The light is always in front of the edge, so the way the rays turn from the edge start to the edge end only depends on the edge.
            //Reading it from the edge stays exact even when the light sits on the edge
            int turnDirection = Math.Sign(VectorHelper.Cross(edge.TowardsSolid, edgeEnd - edgeStart));

            float shadowAngle;
            if (lightDistanceInFrontOfEdge > LightOnEdgeLineTolerance)
                shadowAngle = Math.Abs(VectorHelper.GetAngle(lightToEdgeStart, lightToEdgeEnd));
            else
            {
                //The light sits on the edge's line: between the edge's ends, the whole solid side is in shadow.
                //At or past an end, the rays all run along the edge and the shadow has no width
                bool lightStrictlyBetweenEdgeEnds = lightToEdgeDistance <= LightOnEdgeLineTolerance
                    && lightToEdgeStart.Length() > LightOnEdgeLineTolerance
                    && lightToEdgeEnd.Length() > LightOnEdgeLineTolerance;

                if (!lightStrictlyBetweenEdgeEnds)
                    return;

                shadowAngle = MathHelper.Pi;
            }

            List<Vector2> shadow = new() { edgeStart, ProjectOntoCellBorder(lightToEdgeStart) };
            shadow.AddRange(CellCornersInShadow(lightToEdgeStart, shadowAngle, turnDirection));
            shadow.Add(ProjectOntoCellBorder(lightToEdgeEnd));
            shadow.Add(edgeEnd);

            for (int i = 0; i < shadow.Count; i++)
                shadow[i] += light.RenderTargetPosition;

            Drawing.DrawConvexPolygon(shadow, Color.Transparent);
        }

        //The cell border is where the bigger of |x| and |y| from the light reaches half the cell
        private static Vector2 ProjectOntoCellBorder(Vector2 direction)
        {
            float biggerComponent = Math.Max(Math.Abs(direction.X), Math.Abs(direction.Y));
            return lightPositionInCell + direction * (MaxLightSize / 2 / biggerComponent);
        }

        private static List<Vector2> CellCornersInShadow(Vector2 lightToEdgeStart, float shadowAngle, int turnDirection)
        {
            List<Vector2> cornersInShadow = new();
            List<float> cornerAngles = new();

            foreach (Vector2 corner in cellCorners)
            {
                float angleFromEdgeStart = TurnAngle(lightToEdgeStart, corner - lightPositionInCell, turnDirection);
                if (angleFromEdgeStart >= shadowAngle)
                    continue;

                int sortedIndex = 0;
                while (sortedIndex < cornerAngles.Count && cornerAngles[sortedIndex] < angleFromEdgeStart)
                    sortedIndex++;

                cornersInShadow.Insert(sortedIndex, corner);
                cornerAngles.Insert(sortedIndex, angleFromEdgeStart);
            }

            return cornersInShadow;
        }

        //Angle to turn from "from" to "to" when only turning in turnDirection (1 clockwise, -1 counterclockwise), between 0 and 2 Pi
        private static float TurnAngle(Vector2 from, Vector2 to, int turnDirection)
        {
            float angle = VectorHelper.GetAngle(from, to) * turnDirection;
            return angle < 0 ? angle + MathHelper.TwoPi : angle;
        }

        public static void DrawAllLights()
        {
            for (int i = 0; i < lightNum; i++)
            {
                Light l = lights[i];

                Drawing.Draw(Engine.LightsRenderTarget, l.WorldPosition - new Vector2(MaxLightSize) / 2, new Rectangle(l.RenderTargetPosition.ToPoint(), new Point(MaxLightSize, MaxLightSize)), Color.White, 0, Vector2.Zero, Vector2.One, SpriteEffects.None);
            }

            lightNum = 0;
        }
    }
}
