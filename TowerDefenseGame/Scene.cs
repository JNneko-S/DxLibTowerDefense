namespace TowerDefenseGame;

public class Scene : Node
{
    public override void Ready()
    {
        
    }

    public override void Process()
    {
        
    }

    public override void Paint()
    {
        Children.ForEach(child => child.Paint());
    }
}