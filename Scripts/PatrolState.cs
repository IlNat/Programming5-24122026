using Godot;

// Ходит по точкам, пока не заметит игрока
public partial class PatrolState : State
{
    [Export] private Godot.Collections.Array<Marker3D> _points;
    [Export] public float MoveSpeed { get; set; } = 2f;
    [Export] public float DetectionRadius { get; set; } = 5f;
    [Export] public float ReachDistance { get; set; } = 0.2f;

    private int _index;

    public override void Enter() => Enemy.SetColor(Colors.Green);

    public override void Process(double delta)
    {
        if (Enemy.DistanceToTarget <= DetectionRadius)
        {
            Machine.ChangeState<ChaseState>();
            return;
        }

        Vector3 point = _points[_index].GlobalPosition;
        Enemy.MoveTowards(point, MoveSpeed);

        if (Enemy.FlatDistance(point) < ReachDistance)
            _index = (_index + 1) % _points.Count;
    }
}