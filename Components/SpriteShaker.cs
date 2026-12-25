using Microsoft.Xna.Framework;

namespace Fiourp
{
    public class SpriteShaker : Shaker
    {
        public Sprite Sprite;

        public SpriteShaker(float time, float intensity, Sprite sprite) : base(time, intensity)
        {
            Sprite = sprite;
        }

        public override void Update()
        {
            Vector2 previousOffset = Offset;
            base.Update();
            Sprite.Offset += Offset - previousOffset;
        }

        public override void Removed()
        {
            base.Removed();

            Sprite.Offset -= Offset;
        }
    }
}
