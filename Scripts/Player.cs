using Godot;

/// Движение игрока по плоскости (WASD). 
public partial class Player : CharacterBody3D
{
    [Export] public float MoveSpeed { get; set; } = 5f;
    [Export] public Health Health { get; private set; }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        Velocity = new Vector3(input.X, 0, input.Y) * MoveSpeed;
        MoveAndSlide();
    }
}