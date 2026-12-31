using Microsoft.Xna.Framework;

namespace Fiourp
{
    public class ParticleSystem
    {
        private static int maxParticles = 3000;
        public float LayerDepth = 0;

        private int index = 0;
        public Particle[] Particles = new Particle[maxParticles];

        public ParticleSystem()
        { }


        public void Emit(Particle particle)
        {
            Particles[index] = particle;
            index++;

            if (index >= maxParticles)
                index = 0;
        }

        public void Emit(Particle particle, int amount)
        {
            for (int i = 0; i < amount; i++)
                Emit(particle);
        }

        public void Emit(ParticleType particle, int amount, Vector2 position, Entity followed, float direction, Color color)
        {
            for (int i = 0; i < amount; i++)
                Emit(particle.Create(followed, position, direction, color));
        }

        public void Emit(ParticleType particle, Rectangle rectangle, int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                Vector2 position = new Vector2(Rand.NextFloat(rectangle.X, rectangle.Right - particle.Size / 2), Rand.NextFloat(rectangle.Y, rectangle.Bottom - particle.Size / 2));
                Emit(particle.Create(position));
            }
        }

        public void Emit(ParticleType particle, Vector2 lineBegin, Vector2 lineEnd, int amount, float direction)
        {
            for (int i = 0; i < amount; i++)
            {
                Vector2 position = lineBegin + (lineEnd - lineBegin) * Rand.NextDouble();
                Emit(particle.Create(null, position, direction));
            }
        }

        public void Emit(ParticleType particle, int amount, Rectangle rectangle, Entity followed, float direction, Color color)
        {
            for (int i = 0; i < amount; i++)
            {
                Vector2 position = new Vector2(Rand.NextFloat(rectangle.X, rectangle.Right - particle.Size / 2), Rand.NextFloat(rectangle.Y, rectangle.Bottom - particle.Size / 2));
                Emit(particle.Create(followed, position, direction, color));
            }
        }

        public void Emit(ParticleType particle, Vector2 position, int amount = 1)
        {
            for (int i = 0; i < amount; i++)
                Emit(particle.Create(position));
        }

        public void Emit(ParticleType particle, Vector2 position, Entity followed, int amount = 1)
        {
            for (int i = 0; i < amount; i++)
                Emit(particle.Create(followed, position));
        }

        public void Emit(ParticleType particle, Rectangle rectangle, Entity followed, int amount = 1)
        {
            for (int i = 0; i < amount; i++)
            {
                Vector2 position = new Vector2(Rand.NextFloat(rectangle.X, rectangle.Right - particle.Size / 2), Rand.NextFloat(rectangle.Y, rectangle.Bottom - particle.Size / 2));
                Emit(particle.Create(followed, position));
            }
        }

        public void Update()
        {
            for (int i = Particles.Length - 1; i >= 0; i--)
                if (Particles[i] != null && Particles[i].Active)
                    Particles[i].Update();
                else
                    Particles[i] = null;
        }

        public void Render()
        {
            foreach (Particle particle in Particles)
                if (particle != null && particle.Visible)
                    particle.Render();
        }
    }
}
