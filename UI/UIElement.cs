namespace Fiourp
{
    public enum UILayer { Game, Menus, OverMenus }

    public abstract class UIElement
    {
        public virtual UILayer Layer => UILayer.Game;
        public virtual bool BlocksMenus => false;

        public abstract void Update();
        public abstract void Render();
    }
}
