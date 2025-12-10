using System.Diagnostics;

namespace TowerDefenseGame;

public class Camera : Node
{
    public float maxZoom;
    public float minZoom;
    
    public float Zoom
    {
        set => field = Math.Clamp(value, minZoom, maxZoom);
        get;
    }

    public Camera()
    {
        maxZoom = 3.0f;
        minZoom = 0.25f;
        Zoom = 1.0f;
    }
}