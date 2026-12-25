using Microsoft.Xna.Framework;
using System;

namespace Fiourp
{
    public class TrailRenderer : Component
    {
        public ParticleType Trail;

        public Vector2 LocalPosition;
        public float VelocitySizeMultiplier;
        public float MaxSize;

        /// <summary>
        /// Particles emitted per second of game time, so the trail looks the same at any frame rate.
        /// </summary>
        public float EmissionRate = 120;

        public Func<bool> Condition;

        private Vector2 previousPos;
        private float emissionTimer;

        public TrailRenderer(ParticleType trail, Vector2 localPosition, float velocitySizeMultiplier, float maxSize)
        {
            Trail = trail;
            LocalPosition = localPosition;
            VelocitySizeMultiplier = velocitySizeMultiplier;
            MaxSize = maxSize;
        }

        public override void Added()
        {
            base.Added();
            previousPos = ParentEntity.Pos;
            emissionTimer = 0;
        }

        public override void Update()
        {
            base.Update();

            Vector2 oldPos = previousPos;
            previousPos = ParentEntity.Pos;

            if (Condition != null && !Condition())
            {
                emissionTimer = 0;
                return;
            }

            float speed = ParentEntity is Kinematic kinematic ? kinematic.Velocity.Length() : ((ParentEntity.Pos - oldPos) / Engine.Deltatime).Length();
            float size = Math.Min(Trail.Size * speed * VelocitySizeMultiplier, MaxSize);

            float emissionInterval = 1 / EmissionRate;
            emissionTimer += Engine.Deltatime;

            //Several particles in one update are spread between the previous and the current position
            int count = (int)(emissionTimer / emissionInterval + 0.001f); //Tolerance for float rounding when Deltatime equals the interval
            for (int i = 1; i <= count; i++)
                Emit(Vector2.Lerp(oldPos, ParentEntity.Pos, (float)i / count), size);

            emissionTimer -= count * emissionInterval;
        }

        private void Emit(Vector2 position, float size)
        {
            Particle p = Trail.Create(position + LocalPosition);
            p.StartSize = size;
            p.Pos -= Vector2.One * size / 2;

            Engine.CurrentMap.MiddlegroundSystem.Emit(p);
        }
    }
}
