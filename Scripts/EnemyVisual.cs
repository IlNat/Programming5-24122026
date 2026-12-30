using Godot;

// Отвечает за внешний вид врага
public partial class EnemyVisual : Node
{
    [Export] private MeshInstance3D _mesh;

    public void SetColor(Color color) =>
        _mesh.MaterialOverride = new StandardMaterial3D { AlbedoColor = color };
}