using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace Fiourp
{
    public class Sprite : Component
    {
        public static Sprite None => new Sprite();

        public Texture2D Texture;
        public NineSlice NineSliceSettings;
        public Effect PixelShader = null;

        public Color Color = Color.White;
        public Vector2 Origin = Vector2.Zero; //This is relative to the size of the TEXTURE not the entity
        public Vector2 Offset = Vector2.Zero;
        public Vector2 Scale = Vector2.One;
        public SpriteEffects SpriteEffect = SpriteEffects.None;
        public float LayerDepth = 0.5f;

        public Rectangle? DestinationRectangle = null;
        public Rectangle? SourceRectangle = null;

        private float rotation = 0;
        public float Rotation
        {
            get => rotation;
            set => rotation = value % ((float)Math.PI * 2);
        }

        public int Width => SourceRectangle?.Width ?? Texture.Width;
        public int Height => SourceRectangle?.Height ?? Texture.Height;

        public Action OnLastFrame;
        public Action OnLoop;
        public Action OnChange;
        public Action OnFrameChange;

        public Animation CurrentAnimation;
        public int CurrentFrame;
        public Texture2D CurrentAnimationFrame => CurrentAnimation.Frames[CurrentFrame];
        public string CurrentFrameTag => CurrentAnimation.FrameTags[CurrentFrame];

        private Dictionary<string, Animation> animations = new();
        private bool animating;
        private float animTimer;
        private int currentLoopAmount;

        public Sprite() { }

        public Sprite(Texture2D texture)
        {
            Texture = texture;
        }

        public Sprite(Color color)
        {
            Texture = Drawing.PointTexture;
            Color = color;
        }

        public Sprite(NineSlice nineSliceSettings)
        {
            NineSliceSettings = nineSliceSettings;
        }

        public Sprite Copy()
        {
            Sprite copy = (Sprite)MemberwiseClone();
            copy.ParentEntity = null;
            return copy;
        }

        public override string ToString()
            => $"Sprite: Texture: {Texture.Name}, {Color}, layerDepth: {LayerDepth}, Rect: {DestinationRectangle}, Origin {Origin}, " +
                $"Scale: {Scale}, Rotation {Rotation}, SpriteEffects: {SpriteEffect}";

        public void Add(string id, Animation animation)
            => animations[id] = animation;

        public void Add(AnimData animData)
        {
            foreach (KeyValuePair<string, Animation> data in animData.Animations)
                animations[data.Key] = data.Value;

            if (CurrentAnimation == null && animData.StartAnimationId != "")
                Play(animData.StartAnimationId);
        }

        public void Play(string id)
        {
#if DEBUG
            if (!animations.ContainsKey(id))
                throw new Exception("No Animation defined for Id " + id);
#endif
            if (CurrentAnimation != null && CurrentAnimation.Frames != animations[id].Frames)
                OnChange?.Invoke();

            CurrentAnimation = animations[id];
            Texture = CurrentAnimation.Frames[0];
            CurrentFrame = 0;
            animTimer = 0;
            animating = true;
            currentLoopAmount = 0;
        }

        public override void Update()
        {
            NineSliceSettings?.Update();

            if (!animating)
                return;

            animTimer += Engine.Deltatime;

            if (animTimer >= CurrentAnimation.Delays[CurrentFrame])
                NextFrame();
        }

        private void NextFrame()
        {
            animTimer -= CurrentAnimation.Delays[CurrentFrame];

            if (CurrentFrame == CurrentAnimation.Frames.Length - 1)
            {
                FinishAnimation();
                return;
            }

            CurrentFrame++;
            Texture = CurrentAnimation.Frames[CurrentFrame];
            OnFrameChange?.Invoke();
        }

        private void FinishAnimation()
        {
            Animation finished = CurrentAnimation;
            OnLastFrame?.Invoke();

            if (CurrentAnimation != finished)
                return;

            if (string.IsNullOrEmpty(finished.GoTo))
                animating = false;
            else if ((animations[finished.GoTo] == finished || finished.IsLoop) && currentLoopAmount < finished.LoopAmount)
                LoopAnimation();
            else
                Play(finished.GoTo);
        }

        private void LoopAnimation()
        {
            CurrentFrame = 0;
            currentLoopAmount++;
            Texture = CurrentAnimation.Frames[CurrentFrame];
            OnLoop?.Invoke();
        }

        public override void Render()
        {
            if (PixelShader != Drawing.GetCurrentPixelShader())
                Drawing.SwitchPixelShader(PixelShader);

            RenderNineSlice();

            if (Texture == null)
                return;

            if (DestinationRectangle is Rectangle destination)
                Drawing.Draw(Texture, destination, Color, Rotation, Origin, Scale, SpriteEffect, LayerDepth);
            else
                Drawing.Draw(Texture, ParentEntity.Pos + Offset, SourceRectangle, Color, Rotation, Origin, GetDrawScale(), SpriteEffect, LayerDepth);
        }

        private void RenderNineSlice()
        {
            if (NineSliceSettings != null && ParentEntity is Kinematic kinematic && kinematic.Collider is AABBCollider aabbCollider)
                NineSliceSettings.Draw(aabbCollider.Width, aabbCollider.Height, this);
        }

        //A color sprite is a single pixel, stretched to the size of its entity
        private Vector2 GetDrawScale()
        {
            if (Texture != Drawing.PointTexture)
                return Scale;

            //The bounds of a BoxCollider grow when it's rotated, but the sprite is already drawn rotated
            if (ParentEntity is Kinematic { Collider: BoxCollider box })
                return new Vector2(box.Width, box.Height) * Scale;

            Rectangle bounds = ParentEntity is Kinematic kinematic ? kinematic.Collider.Bounds : Texture.Bounds;
            return bounds.Size.ToVector2() * Scale;
        }

        public void Draw(Vector2 position)
            => Drawing.Draw(Texture, position, SourceRectangle, Color, Rotation, Origin, Scale, SpriteEffect, LayerDepth);
    }
}
