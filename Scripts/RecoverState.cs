using Godot;

// Стоит и лечится, потом выбирает, что делать дальше
public partial class RecoverState : State
{
    [Export] public int HealAmount { get; set; } = 10;
    [Export] public float HealInterval { get; set; } = 0.5f;
    [Export] public float MaxTime { get; set; } = 6f;
    [Export] public float ChaseRadius { get; set; } = 5f;

    private double _healTimer;
    private double _totalTimer;

    public override void Enter()
    {
        Enemy.SetColor(Colors.White);
        _healTimer = HealInterval;
        _totalTimer = MaxTime;
    }

    public override void Process(double delta)
    {
        _healTimer -= delta;
        _totalTimer -= delta;

        if (_healTimer <= 0)
        {
            Enemy.Health.Heal(HealAmount);
            _healTimer = HealInterval;
        }

        if (Enemy.Health.Current < Enemy.Health.MaxHealth && _totalTimer > 0)
            return;

        if (Enemy.DistanceToTarget <= Enemy.AttackRange)
            Machine.ChangeState<AttackState>();
        else if (Enemy.DistanceToTarget <= ChaseRadius)
            Machine.ChangeState<ChaseState>();
        else
            Machine.ChangeState<PatrolState>();
    }
}