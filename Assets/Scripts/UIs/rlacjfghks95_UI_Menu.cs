using UnityEngine;
using TMPro;

public class rlacjfghks95_UI_Menu : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;

    public void OnClickSaveGame()
    {
        FindFirstObjectByType<rlacjfghks95_GameSceneContext>().SaveCurrentGameState();
        messageText.text = "Save Succeed!";
    }

    public void OnClickLeaveGame()
    {
        Time.timeScale = 1f;
        rlacjfghks95_Managers.Scene.Load(rlacjfghks95_Define.Scene.Lobby);
    }

    public void OnClickResetGame()
    {
        Time.timeScale = 1f;
        rlacjfghks95_Managers.Data.ResetGame();
        rlacjfghks95_Managers.Scene.ReloadCurrentScene();
    }

    public void OnClickControls()
    {
        messageText.text = "WASD: Move\nMouse: Look Around\nSpace: Jump\nShift: Dash\nLeft Click: Melee Attack\nRight Click: Charge/Fire Bazooka";
    }

    public void OnClickTips()
    {
        messageText.text = "TIP:\n Nearby bazooka explosions can give you a burst of acceleration.\nDestroy the defenses surrounding the boss to gain the upper hand.";
    }
}
