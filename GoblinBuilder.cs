using Godot;

// Конкретный строитель: гоблин (урон - слабый, скорость - быстрый, цвет - зелёный)
public class GoblinBuilder : EnemyBuilder
{
	private const int GoblinHP = 30;
	private const int GoblinDamage = 10;
	private const float GoblinSpeed = 150.0f;
	private const int GoblinSpriteSize = 32;

	public override void BuildHP()
	{
		_product.HP = GoblinHP;
	}

	public override void BuildDamage()
	{
		_product.Damage = GoblinDamage;
	}

	public override void BuildSpeed()
	{
		_product.Speed = GoblinSpeed;
	}

	public override void BuildSprite()
	{
		_product.Sprite = CreateColorTexture(Colors.ForestGreen, GoblinSpriteSize);
	}

	public override void BuildBehavior()
	{
		_product.Behavior = EnemyBehavior.Walk;
	}
}
