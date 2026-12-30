using Godot;

/// Хранит текущее состояние и переключает его по запросу. 
public partial class StateMachine : Node
{
    [Export] public Enemy Enemy { get; private set; }
    [Export] private State _initialState;

    private State _currentState;

    public override void _Ready()
    {
        foreach (Node child in GetChildren())
            if (child is State state)
                state.Machine = this;

        // Ждём, пока вся сцена будет готова
        Callable.From(() => SwitchTo(_initialState)).CallDeferred();
    }

    public override void _PhysicsProcess(double delta) => _currentState?.Process(delta);

    /// Вызывается из состояний 
    public void ChangeState<T>() where T : State
    {
        foreach (Node child in GetChildren())
        {
            if (child is T next)
            {
                SwitchTo(next);
                return;
            }
        }
        GD.PushError($"Нет состояния {typeof(T).Name}");
    }

    private void SwitchTo(State next)
    {
        _currentState?.Exit();
        _currentState = next;
        _currentState?.Enter();
    }
}