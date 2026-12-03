using Godot;
using System;

public partial class Cannon : Node2D
{
    [Export] public PackedScene BulletScene { get; set; } // Deixar sempre os parametros de forma personalizavel no inspetor
    [Export] public Marker2D ShootPos { get; set; }
    [Export] public float CooldownTime { get; set; } = 1.0f;

    private bool _canShoot = true;
    private Timer _cooldownTimer;

    private Vector2 MouseDirection => GetGlobalMousePosition();
    private Vector2 MouseDistance => MouseDirection - GlobalPosition;

    private double TargetDirection => MouseDistance.Angle() + Math.PI / 2;
    private double RotationSpeed { get; set; } = 10.0f;

    public override void _Ready()
    {
        base._Ready();

        // Timer único para cooldown (filho do cannon)
        _cooldownTimer = new Timer
        {
            WaitTime = CooldownTime,
            OneShot = true,
            Autostart = false
        };

        AddChild(_cooldownTimer);
        _cooldownTimer.Timeout += () => _canShoot = true;
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        LookToMouse(delta);
        if (Input.IsActionJustPressed("Shoot"))
        {
            Shoot();
        }
    }

    private void LookToMouse(double delta)
    {
        if (MouseDirection == Vector2.Zero) { return; } // Evita erro caso o Mouse estiver encima do Player
        Rotation = (float)Mathf.LerpAngle(
          Rotation,
          TargetDirection,
          RotationSpeed * (float)delta
        );
    }

    public void Shoot()
    {
        // Verificação iniciais (fail-fast)
        if (BulletScene is null || ShootPos is null)
        {
            GD.PrintErr("BulletScene ou ShootPos não definidos no inspector!");
            return;
        }

        if (!_canShoot) return; // Evita tiros durante cooldown

        _canShoot = false;
        _cooldownTimer.Start(); // Reinicia o cooldown

        // Instancia e posiciona o bullet
        Node2D bullet = BulletScene.Instantiate<Node2D>();
        GetTree().Root.AddChild(bullet);
        bullet.GlobalPosition = ShootPos.GlobalPosition;
        bullet.GlobalRotation = ShootPos.GlobalRotation - Mathf.Pi / 2; // Usa constante Godot
    }
}
