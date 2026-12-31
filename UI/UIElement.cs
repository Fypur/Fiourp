namespace Fiourp
{
    public enum UILayer { Game, Menus }

    public abstract class UIElement
    {
        public virtual UILayer Layer => UILayer.Game;

        public abstract void Update();
        public abstract void Render();
    }
}
