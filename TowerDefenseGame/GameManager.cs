using DxLibManageWrapper;

namespace TowerDefenseGame.DLMW;

public enum SceneType
{
    TitleScreen,
    GameMain,
    GameOver,
    Debug01
}

public class GameManager
{
    private Dictionary<SceneType, Scene> scenes;
    private Scene? currentScene;
    
    public GameManager()
    {
        scenes = new Dictionary<SceneType, Scene>()
        {
            { SceneType.Debug01, new TestScene() }
        };
        
        ChangeScene(SceneType.Debug01);
    }

    public void Process()
    {
        currentScene?.Process();
    }

    public void Paint()
    {
        currentScene?.Paint();
    }

    public void ChangeScene(SceneType scene)
    {
        currentScene = scenes[scene];
        currentScene?.Ready();
    }
}