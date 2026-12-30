using Godot;

// Убегает от игрока, пока не окажется далеко или не выйдет время
public partial class RetreatState : State
{
    [Export] public float MoveSpeed { get; set; } = 4f;
    [Export] public float SafeDistance { get; set; } = 8f;
    [Export] public float MaxTime { get; set; } = 4f;

    private double _timer;

    public override void Enter()
    {
        Enemy.SetColor(Colors.Blue);
        _timer = MaxTime;
    }

    public override void Process(double delta)
    {
        _timer -= delta;
        if (Enemy.DistanceToTarget >= SafeDistance || _timer <= 0)
        {
            Machine.ChangeState<RecoverState>();
            return;
        }

        Vector3 away = Enemy.GlobalPosition - Enemy.Target.GlobalPosition;
        Enemy.MoveTowards(Enemy.GlobalPosition + away, MoveSpeed);
    }
}