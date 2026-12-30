using Godot;

// Здоровье: получает урон и лечится
public partial class Health : Node
{
    [Export] public int MaxHealth { get; set; } = 100;
    public int Current { get; private set; }

    public override void _Ready() => Current = MaxHealth;

    public void TakeDamage(int amount)
    {
        Current = Mathf.Max(Current - amount, 0);
        GD.Print($"{GetParent().Name}: {Current} HP");
    }

    public void Heal(int amount) => Current = Mathf.Min(Current + amount, MaxHealth);
}