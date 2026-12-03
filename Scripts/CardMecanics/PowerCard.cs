using Godot;

public partial class PowerCard : Node2D
{
    [Export] public CardData Data;

    public override void _Ready()
    {
        GetParent<Label>().Name = Data.CardName;
        GetParent<RichTextLabel>().Name = Data.Description;
        GetNode<Sprite2D>("%Icon").Texture = Data.Icon;
        // Still Working...
    }
}
