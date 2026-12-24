using Godot;

// Абстрактный строитель: описывает шаги создания врага
public abstract class EnemyBuilder
{
	protected EnemyData _product = new EnemyData();

	public abstract void BuildHP();
	public abstract void BuildDamage();
	public abstract void BuildSpeed();
	public abstract void BuildSprite();
	public abstract void BuildBehavior();

	// Отдаёт готового врага и сразу заводит новый продукт,
	// чтобы следующие враги не делили один и тот же объект
	public EnemyData GetResult()
	{
		EnemyData result = _product;
		_product = new EnemyData();
		return result;
	}

	// Рисует спрайт-заглушку: квадрат одного цвета
	protected static Texture2D CreateColorTexture(Color color, int size)
	{
		Image image = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
		image.Fill(color);
		return ImageTexture.CreateFromImage(image);
	}
}
