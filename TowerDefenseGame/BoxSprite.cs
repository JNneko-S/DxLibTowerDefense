using DxLibManageWrapper;

namespace TowerDefenseGame;

public class BoxSprite : Node
{
    public override void Paint()
    {
        Draw.Box(Position.X, Position.Y, Position.X + 10, Position.Y + 10, DLMWColor.White);
    }
}