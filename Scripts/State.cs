using Godot;

/// Базовый класс состояния. 
public abstract partial class State : Node
{
    public StateMachine Machine { get; set; }
    protected Enemy Enemy => Machine.Enemy;

    public virtual void Enter() { }
    public virtual void Process(double delta) { }
    public virtual void Exit() { }
}