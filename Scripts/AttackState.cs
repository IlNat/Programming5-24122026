using Godot;

// Бьёт игрока с паузой между ударами
public partial class AttackState : State
{
    [Export] public int Damage { get; set; } = 10;
    [Export] public float Cooldown { get; set; } = 1f;
    [Export] public float FirstHitDelay { get; set; } = 0.5f;
    [Export] public float RangeMargin { get; set; } = 0.5f;

    private double _timer;

    public override void Enter()
    {
        Enemy.SetColor(Colors.Red);
        _timer = FirstHitDelay; // замах перед первым ударом
    }

    public override void Process(double delta)
    {
        if (Enemy.IsHurt)
        {
            Machine.ChangeState<RetreatState>();
            return;
        }
        
        // Запас 0.5, чтобы состояния не мигали на границе
        if (Enemy.DistanceToTarget > Enemy.AttackRange + RangeMargin)
        {
            Machine.ChangeState<ChaseState>();
            return;
        }

        _timer -= delta;
        if (_timer > 0)
            return;

        Health health = Enemy.Target.Health;
        health.TakeDamage(Damage);
        if (health.Current == 0)
        {
            GD.Print("Игрок погиб, перезапуск");
            GetTree().ReloadCurrentScene();
            return;
        }
        
        _timer = Cooldown;
    }
}