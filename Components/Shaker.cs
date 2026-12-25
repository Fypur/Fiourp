using Microsoft.Xna.Framework;

namespace Fiourp
{
    public class Shaker : Component
    {
        public float Time;
        public float Intensity;

        public Vector2 Offset { get; private set; }

        public Shaker(float time, float intensity)
        {
            Time = time;
            Intensity = intensity;
        }

        public override void Update()
        {
            if (Time <= 0)
            {
                SelfDestroy();
                return;
            }

            Vector2 random = new Vector2(Rand.NextFloat(-1, 1), Rand.NextFloat(-1, 1)) * Intensity;
            Offset = Vector2.Clamp(Offset + random, new Vector2(-Intensity), new Vector2(Intensity));

            Time -= Engine.Deltatime;
        }
    }
}
