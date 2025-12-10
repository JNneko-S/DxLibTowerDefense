using System.Diagnostics;
using DxLibManageWrapper;
using TowerDefenseGame.DLMW;

namespace TowerDefenseGame;

internal class MainProgram
{
    
    private static void Main()
    {
        //	ウィンドウモードにする
        Window.ChangeMode(WindowMode.Windowed);

        //	ウィンドウサイズを変更する
        Window.SetSize(1280, 960);

        //	DXライブラリの初期化
        if (Library.Init() == DLMWResult.Failed)
            return;

        /*	初期化処理や読み込み処理などここから	*/

        const float FPS = 60;
        double TimeForCount = 0d;
        long StartTime = Game.GetNowCount();
        long LastTime = StartTime;
        double LowLimit = 0.0166666d; //60fps
        double HighLimit = 0.0333333d; //30fps
        
        
        GameManager gameManager = new GameManager();
        

        /*	初期化処理や読み込み処理などここまで	*/

        //	ゲームループ
        while (Game.ProcessMessage() == DLMWResult.Succeeded)
        {
            long CurrentTime = Game.GetNowCount();
            double DeltaTime = (CurrentTime - LastTime) / 1000000d;

            if (DeltaTime < 1 / FPS)
            {
                while (Game.ProcessMessage() == DLMWResult.Succeeded && DeltaTime < 1 / FPS)
                {
                    CurrentTime = Game.GetNowCount();
                    DeltaTime = (CurrentTime - LastTime) / 1000000d;
                    if (DeltaTime < LowLimit) DeltaTime = LowLimit;
                    else if (DeltaTime >= HighLimit) DeltaTime = HighLimit;
                }
            }

            LastTime = CurrentTime;
            
            gameManager.Process();
            gameManager.Paint();
            
            //	キー入力の監視
            Input.UpdateAllKeyStates();

            //	エスケープキーが押されたらゲームを終了する
            if (Input.GetKeyState(KeyboardKey.Escape, out bool escPressed) == DLMWResult.Succeeded &&
                escPressed == true)
            {
                break;
            }

            //	描画結果をウィンドウ表面に表示する
            Screen.Flip();

            //	現在のスクリーンの内容をクリアする
            Screen.Clear();

            /*	ゲームロジックここから	*/

            /*	ゲームロジックここまで	*/
        }

        //	DXライブラリの終了
        Library.End();
    }
}