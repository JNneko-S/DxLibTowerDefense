using System.Numerics;

namespace TowerDefenseGame;

public class Node
{
    public Node Owner { set; get; }
    public bool Deleted = false;
    public Vector2 Position { set; get; }
    public List<Node> Children { private set; get; } = new List<Node>();

    public virtual void Ready()
    {
        
    }

    public virtual void Process()
    {
        
    }

    public virtual void Paint(Vector2 cameraPosition, float zoom)
    {
        
    }
}