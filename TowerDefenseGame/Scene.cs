using System.Diagnostics;
using System.Numerics;

namespace TowerDefenseGame;

public class Scene : Node
{
    protected Camera camera;

    public Scene()
    {
        camera = new Camera();
    }

    public override void Ready()
    {
        Debug.WriteLine(camera.Zoom);
        camera.Position = new Vector2(0, 0);
        Children.Add(camera);
    }

    public override void Process()
    {
        
    }

    public override void Paint(Vector2 cameraPosition, float zoom)
    {
        Children.ForEach(child => child.Paint(cameraPosition, zoom));
    }

    public void Paint() //GameManager用に使う描画関数
    {
        Paint(camera.Position, camera.Zoom);
    }
}