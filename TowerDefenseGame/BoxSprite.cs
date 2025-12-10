using System.Diagnostics;
using System.Numerics;
using DxLibManageWrapper;

namespace TowerDefenseGame;

public class BoxSprite : Node
{
    private Vector2 size;

    public BoxSprite(Vector2 size)
    {
        this.size = size;
    }
    
    public override void Paint(Vector2 cameraPosition, float zoom)
    {
        var screenPosition = (Position - cameraPosition) * zoom;
        var screenSize = size * zoom;
        Debug.WriteLine($"ZOOM : {zoom}    screenSize : {screenSize}");
        Draw.Box(screenPosition.X, screenPosition.Y, screenPosition.X + screenSize.X, screenPosition.Y + screenSize.Y, DLMWColor.White);
    }
}