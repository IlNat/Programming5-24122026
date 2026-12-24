using Godot;

// Конкретный строитель: дракон (размер - крупный, урон - сильный, скорость - медленный, цвет - красный)
public class DragonBuilder : EnemyBuilder
{
	private const int DragonHP = 200;
	private const int DragonDamage = 50;
	private const float DragonSpeed = 80.0f;
	private const int DragonSpriteSize = 64;

	public override void BuildHP()
	{
		_product.HP = DragonHP;
	}

	public override void BuildDamage()
	{
		_product.Damage = DragonDamage;
	}

	public override void BuildSpeed()
	{
		_product.Speed = DragonSpeed;
	}

	public override void BuildSprite()
	{
		_product.Sprite = CreateColorTexture(Colors.Crimson, DragonSpriteSize);
	}

	public override void BuildBehavior()
	{
		_product.Behavior = EnemyBehavior.Wave;
	}
}
