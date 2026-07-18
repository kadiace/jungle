using UnityEngine;

public class rlacjfghks95_GameSceneContext : MonoBehaviour
{
    private const float NormalCameraDistance = 10f;
    private const float BossCameraDistance = 20f;

    [SerializeField] private GameObject bossUi;
    [SerializeField] private GameObject uiMenu;
    [SerializeField] private GameObject clearUi;
    [SerializeField] private GameObject gameOverUi;

    [SerializeField] private rlacjfghks95_PlayerController _player;
    [SerializeField] private rlacjfghks95_BossController _boss;
    [SerializeField] private rlacjfghks95_CameraController _cameraController;

    private bool _isGameEnded;

    private void Start()
    {
        Time.timeScale = 1f;
        rlacjfghks95_Managers.Input.SetMode(rlacjfghks95_Define.InputMode.Player);
        _player = FindFirstObjectByType<rlacjfghks95_PlayerController>();
        _boss = FindFirstObjectByType<rlacjfghks95_BossController>();
        _cameraController = FindFirstObjectByType<rlacjfghks95_CameraController>();
        bossUi.SetActive(false);
        uiMenu.SetActive(false);
        clearUi.SetActive(false);
        gameOverUi.SetActive(false);
        Debug.Log("[rlacjfghks95_GameSceneContext] Game scene initialized.");
    }

    private void Update()
    {
        if (_isGameEnded)
            return;

        if (rlacjfghks95_Managers.Input.WasMenuPressedThisFrame())
            ToggleMenu();

        if (_player == null)
            _player = FindFirstObjectByType<rlacjfghks95_PlayerController>();

        if (_boss == null)
            _boss = FindFirstObjectByType<rlacjfghks95_BossController>();

        if (_cameraController == null)
            _cameraController = FindFirstObjectByType<rlacjfghks95_CameraController>();

        if (_player == null)
            return;

        if (_player.IsDead)
        {
            ShowGameOver();
            return;
        }

        if (_boss != null && _boss.IsDead)
        {
            ShowClear();
            return;
        }

        Vector3 playerPosition = _player.transform.position;
        bool isBossArea = playerPosition.x < -40f && playerPosition.z > 100f;
        bossUi.SetActive(isBossArea);
        _cameraController.SetTargetDistance(isBossArea ? BossCameraDistance : NormalCameraDistance);
    }

    private void ToggleMenu()
    {
        bool isOpen = !uiMenu.activeSelf;
        uiMenu.SetActive(isOpen);
        Time.timeScale = isOpen ? 0f : 1f;
        rlacjfghks95_Managers.Input.SetMode(isOpen ? rlacjfghks95_Define.InputMode.UI : rlacjfghks95_Define.InputMode.Player);
    }

    private void ShowClear()
    {
        _isGameEnded = true;
        clearUi.SetActive(true);
        gameOverUi.SetActive(false);
        uiMenu.SetActive(false);
        bossUi.SetActive(false);

        Time.timeScale = _isGameEnded ? 0f : 1f;
        rlacjfghks95_Managers.Input.SetMode(_isGameEnded ? rlacjfghks95_Define.InputMode.UI : rlacjfghks95_Define.InputMode.Player);
    }

    private void ShowGameOver()
    {
        _isGameEnded = true;
        gameOverUi.SetActive(true);
        clearUi.SetActive(false);
        uiMenu.SetActive(false);
        bossUi.SetActive(false);

        Time.timeScale = _isGameEnded ? 0f : 1f;
        rlacjfghks95_Managers.Input.SetMode(_isGameEnded ? rlacjfghks95_Define.InputMode.UI : rlacjfghks95_Define.InputMode.Player);
    }
}
