using System.Diagnostics;
using System.Numerics;
using DxLibManageWrapper;

namespace TowerDefenseGame;

public class TestScene : Scene
{
    
    
    public override void Ready()
    {
        base.Ready();
        Children.Add(new BoxSprite(new Vector2(50, 50)));
    }

    public override void Process()
    {
        #region Camera移動

        Input.GetKeyState(KeyboardKey.W, out bool isWPressed);
        Input.GetKeyState(KeyboardKey.A, out bool isAPressed);
        Input.GetKeyState(KeyboardKey.S, out bool isSPressed);
        Input.GetKeyState(KeyboardKey.D, out bool isDPressed);
        if (isWPressed)
        {
            camera.Position = camera.Position with { Y = camera.Position.Y - 1 };
        }
        if (isAPressed)
        {
            camera.Position = camera.Position with { X = camera.Position.X - 1 };
        }
        if (isSPressed)
        {
            camera.Position = camera.Position with { Y = camera.Position.Y + 1 };
        }
        if (isDPressed)
        {
            camera.Position = camera.Position with { X = camera.Position.X + 1 };
        }

        #endregion

        #region Camera拡大

        Input.GetMouseButtons(out MouseButtons mouseButtons);
        if ((mouseButtons & MouseButtons.Left) != 0)
        {
            camera.Zoom += 0.01f;
        }

        if ((mouseButtons & MouseButtons.Right) != 0)
        {
            camera.Zoom -= 0.01f;
        }

        #endregion
    }
    
}