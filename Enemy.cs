using Godot;

// Враг на сцене. Параметры приходят из EnemyData
public partial class Enemy : CharacterBody2D
{
	public int HP;
	public int Damage;
	public float Speed;
	public EnemyBehavior Behavior;

	[Export] private float _despawnX = -100.0f;
	[Export] private float _waveAmplitude = 100.0f;
	[Export] private float _waveFrequency = 3.0f;

	private double _lifeTime;

	public override void _PhysicsProcess(double delta)
	{
		_lifeTime += delta;

		Vector2 velocity = new Vector2(-Speed, 0);

		// Волна: скорость по Y — производная синуса, получается плавное покачивание
		if (Behavior == EnemyBehavior.Wave)
		{
			velocity.Y = _waveAmplitude * _waveFrequency * Mathf.Cos(_waveFrequency * (float)_lifeTime);
		}

		Velocity = velocity;
		MoveAndSlide();

		// Враг ушёл за левый край экрана — удаляем
		if (GlobalPosition.X < _despawnX)
		{
			QueueFree();
		}
	}
}
