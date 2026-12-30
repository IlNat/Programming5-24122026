using Godot;

// Атака игрока по пробелу
public partial class PlayerAttack : Node
{
    [Export] private Player _player;
    [Export] private Enemy _enemy;
    [Export] public int Damage { get; set; } = 20;
    [Export] public float AttackRange { get; set; } = 2f;

    public override void _PhysicsProcess(double delta)
    {
        if (Input.IsActionJustPressed("attack") &&
            _player.GlobalPosition.DistanceTo(_enemy.GlobalPosition) <= AttackRange)
            _enemy.Health.TakeDamage(Damage);
    }
}