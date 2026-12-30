using Godot;

// Бежит за игроком, пока не потеряет его
public partial class ChaseState : State
{
    [Export] public float MoveSpeed { get; set; } = 3.5f;
    [Export] public float LoseRadius { get; set; } = 7f;

    public override void Enter() => Enemy.SetColor(Colors.Yellow);

    public override void Process(double delta)
    {
        if (Enemy.IsHurt)
        {
            Machine.ChangeState<RetreatState>();
            return;
        }
        
        if (Enemy.DistanceToTarget > LoseRadius)
        {
            Machine.ChangeState<PatrolState>();
            return;
        }
        
        if (Enemy.DistanceToTarget <= Enemy.AttackRange)
        {
            Machine.ChangeState<AttackState>();
            return;
        }

        Enemy.MoveTowards(Enemy.Target.GlobalPosition, MoveSpeed);
    }
}