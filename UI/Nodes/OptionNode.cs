namespace Fiourp
{
    public abstract class OptionNode : SelectableNode
    {
        public readonly string Name;
        public abstract string Value { get; }

        public OptionNode(string name)
        {
            Name = name;
        }

        public override void Render(MenuNode selected)
            => UI.Theme.RenderOption(this, selected == this);
    }
}
