using Godot;
using System;

// 150, 250, 50;
public partial class Player : CharacterBody2D
{
    [Export] private MovementComponent Movement { get; set; }
    [Export] private HealthComponent Health { get; set; }
    [Export] private AnimationPlayer Animation { get; set; }
    [Export] private ProgressBar HealthBar { get; set; }
    [Export] private Global Global;

    [Export] private Sprite2D Chassi { get; set; }

    [Signal] public delegate void IsDeathEventHandler();

    private Vector2 PlayerDirection { get; set; }
    private float RotationSpeed { get; set; } = 10f;
    private double TargetSide => PlayerDirection.Angle() + Math.PI / 2;

    public override void _Ready()
    {
        base._Ready();
        AddToGroup("Player");

        // Error Check
        if (Health == null) { GD.PrintErr($"There is no {Health.GetClass} setup"); return; }
        if (Movement == null) { GD.PrintErr($"There is no {Movement.GetClass} setup"); return; }
        if (HealthBar == null) { GD.PrintErr($"There is no {HealthBar.GetClass} setup"); return; }

        // Connections
        Health.Depleted += () => EmitSignal(SignalName.IsDeath);
        Health.HealthChanged += (current, max) => { HealthBar.Value = Health.GetHealthPorcentage(); /* PlayerRecieveDamage = true; */ };
        HealthBar.Value = Health.GetHealthPorcentage();

        // Debug
        /*---*/
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);

        PlayerDirection = Input.GetVector(
          "Move_Left",
          "Move_Right",
          "Move_Up",
          "Move_Down"
        );
        ChassiRotation(delta);
        Velocity = Movement.ApplyLinearMovement(PlayerDirection, this);

    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (Health.IsInvencible == true)
        {
            Animation.Play("Invencible");
        }
    }

    private void ChassiRotation(double delta) {
        if (PlayerDirection == Vector2.Zero) return;
        Chassi.Rotation = (float)Mathf.LerpAngle(
            Chassi.Rotation,
            TargetSide,
            RotationSpeed * (float)delta
        );

    }
}
