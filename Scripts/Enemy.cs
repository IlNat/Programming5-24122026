using Godot;

// Враг: умеет двигаться и менять цвет, решения принимают состояния
public partial class Enemy : CharacterBody3D
{
    [Export] public Player Target { get; private set; }
    [Export] private EnemyVisual _visual;
    [Export] public float AttackRange { get; set; } = 1.8f;
    [Export] public Health Health { get; private set; }
    [Export] public int RetreatHealth { get; set; } = 40;
    public bool IsHurt => Health.Current <= RetreatHealth;
    [Export] public float ArenaLimit { get; set; } = 9f;

    public float DistanceToTarget => FlatDistance(Target.GlobalPosition);

    // Расстояние по полу, без учёта высоты
    public float FlatDistance(Vector3 point)
    {
        Vector3 offset = point - GlobalPosition;
        offset.Y = 0;
        return offset.Length();
    }

    public void MoveTowards(Vector3 point, float speed)
    {
        Vector3 direction = point - GlobalPosition;
        direction.Y = 0;
        Velocity = direction.Normalized() * speed;
        MoveAndSlide();

        // Не даём врагу выйти за край пола
        Position = new Vector3(
            Mathf.Clamp(Position.X, -ArenaLimit, ArenaLimit),
            Position.Y,
            Mathf.Clamp(Position.Z, -ArenaLimit, ArenaLimit));
    }

    public void SetColor(Color color) => _visual.SetColor(color);
}