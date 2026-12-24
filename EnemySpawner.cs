using Godot;

// Директор: управляет порядком построения и спавнит врагов по таймеру
public partial class EnemySpawner : Node2D
{
	[Export] private PackedScene _enemyScene;
	[Export] private float _spawnInterval = 2.0f;
	[Export] private float _spawnRadius = 250.0f;

	private Timer _spawnTimer;
	private EnemyBuilder[] _builders;

	public override void _Ready()
	{
		if (_enemyScene == null)
		{
			GD.PushError("EnemySpawner: не назначена сцена врага (Enemy.tscn)");
			return;
		}

		_builders = new EnemyBuilder[] { new GoblinBuilder(), new DragonBuilder() };

		_spawnTimer = new Timer();
		_spawnTimer.WaitTime = _spawnInterval;
		_spawnTimer.Autostart = true;
		_spawnTimer.Timeout += OnSpawnTimerTimeout;
		AddChild(_spawnTimer);
	}

	// По таймеру выбираем случайного строителя и спавним врага
	private void OnSpawnTimerTimeout()
	{
		EnemyBuilder builder = _builders[GD.RandRange(0, _builders.Length - 1)];
		SpawnEnemy(Construct(builder));
	}

	// Вызывает шаги строителя в фиксированном порядке.
	// Конкретных значений директор не знает
	public EnemyData Construct(EnemyBuilder builder)
	{
		builder.BuildHP();
		builder.BuildDamage();
		builder.BuildSpeed();
		builder.BuildBehavior();
		builder.BuildSprite();
		return builder.GetResult();
	}

	// Создаёт врага в случайной точке круга и применяет к нему параметры
	private void SpawnEnemy(EnemyData data)
	{
		Enemy enemy = _enemyScene.Instantiate<Enemy>();

		float radius = (float)GD.RandRange(0.0, _spawnRadius);
		float angle = Mathf.DegToRad((float)GD.RandRange(0.0, 360.0));
		enemy.Position = new Vector2(radius * Mathf.Cos(angle), radius * Mathf.Sin(angle));

		data.ApplyTo(enemy);
		AddChild(enemy);
	}
}
