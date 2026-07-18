using UnityEngine;

public class rlacjfghks95_UI_GameOver : MonoBehaviour
{
    public void OnClickRestartGame()
    {
        Time.timeScale = 1f;
        rlacjfghks95_Managers.Data.ResetGame();
        rlacjfghks95_Managers.Scene.ReloadCurrentScene();
    }
    public void OnClickContinue()
    {
        Time.timeScale = 1f;
        rlacjfghks95_Managers.Scene.ReloadCurrentScene();
    }

    public void OnClickLeaveGame()
    {
        Time.timeScale = 1f;
        rlacjfghks95_Managers.Scene.Load(rlacjfghks95_Define.Scene.Lobby);
    }
}
