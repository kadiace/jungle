using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class rlacjfghks95_UI_Lobby : MonoBehaviour
{
    public void OnClickNewGame()
    {
        rlacjfghks95_Managers.Data.ResetGame();
        rlacjfghks95_Managers.Scene.Load(rlacjfghks95_Define.Scene.Game);
    }

    public void OnClickLoadGame()
    {
        rlacjfghks95_Managers.Scene.Load(rlacjfghks95_Define.Scene.Game);
    }

    public void OnClickExitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
