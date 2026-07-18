using UnityEngine;
using TMPro;

public class rlacjfghks95_UI_Menu : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;

    public void OnClickSaveGame()
    {
        messageText.text = "Save Succeed!";
    }

    public void OnClickLeaveGame()
    {
        rlacjfghks95_Managers.Scene.Load(rlacjfghks95_Define.Scene.Menu);
    }

    public void OnClickResetGame()
    {
        rlacjfghks95_Managers.Scene.ReloadCurrentScene();
    }

    public void OnClickControls()
    {
        messageText.text = "WASD: 이동\nMouse: 시점 전환\nSpace: 점프\nShift: 대시\nLeft Click: 공격\nRight Click: 바주카 충전/발사";
    }

    public void OnClickTips()
    {
        messageText.text = "Tips\n적의 공격을 피하면서 SAM과 보스를 처치하세요.\n보스 구역에 진입하면 카메라가 멀어지고 보스 HP가 표시됩니다.";
    }
}
