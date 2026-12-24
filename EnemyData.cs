using Godot;

// Продукт паттерна Builder: набор параметров врага
[GlobalClass]
public partial class EnemyData : Resource
{
	[Export] public int HP { get; set; }
	[Export] public int Damage { get; set; }
	[Export] public float Speed { get; set; }
	[Export] public Texture2D Sprite { get; set; }
	[Export] public EnemyBehavior Behavior { get; set; }

	// Переносит параметры на ноду врага
	public void ApplyTo(Enemy enemyNode)
	{
		enemyNode.HP = HP;
		enemyNode.Damage = Damage;
		enemyNode.Speed = Speed;
		enemyNode.Behavior = Behavior;
		enemyNode.GetNode<Sprite2D>("Sprite2D").Texture = Sprite;
	}
}
