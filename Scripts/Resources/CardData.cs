using Godot;

[GlobalClass]
public partial class CardData : Resource
{

    [ExportCategory("Upgrade Info")]
    [Export(PropertyHint.PlaceholderText, "e.g. Fire Shoot")]
    public string CardName { get; private set; } = "";

    [Export]
    public Texture2D Icon { get; private set; }

    [Export(PropertyHint.MultilineText)]
    public string Description { get; private set; } = "";

    [ExportCategory("PowerUP's Stats")]
    [Export(PropertyHint.Range, "1, 999, or_greater")]
    public int DamageIncrease { get; private set; } = 0;

    [Export(PropertyHint.Range, "1.0, 90.0, or_greater")]
    public float SpeedIncrease { get; private set; } = 0;

    [Export(PropertyHint.Range, "1.0, 90.0, or_greater")]
    public float HealthIncrease { get; private set; }


}