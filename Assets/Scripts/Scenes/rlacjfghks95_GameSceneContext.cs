using UnityEngine;

public class rlacjfghks95_GameSceneContext : MonoBehaviour
{
    private const float NormalCameraDistance = 10f;
    private const float BossCameraDistance = 20f;

    [SerializeField] private GameObject bossUi;
    [SerializeField] private GameObject uiMenu;

    [SerializeField] private rlacjfghks95_PlayerController _player;
    [SerializeField] private rlacjfghks95_CameraController _cameraController;

    private void Start()
    {
        Time.timeScale = 1f;
        rlacjfghks95_Managers.Input.SetMode(rlacjfghks95_Define.InputMode.Player);
        _player = FindFirstObjectByType<rlacjfghks95_PlayerController>();
        _cameraController = FindFirstObjectByType<rlacjfghks95_CameraController>();
        bossUi.SetActive(false);
        uiMenu.SetActive(false);
        Debug.Log("[rlacjfghks95_GameSceneContext] Game scene initialized.");
    }

    private void Update()
    {
        if (rlacjfghks95_Managers.Input.WasMenuPressedThisFrame())
            ToggleMenu();

        if (_player == null)
            _player = FindFirstObjectByType<rlacjfghks95_PlayerController>();

        if (_cameraController == null)
            _cameraController = FindFirstObjectByType<rlacjfghks95_CameraController>();

        if (_player == null)
            return;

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
}
