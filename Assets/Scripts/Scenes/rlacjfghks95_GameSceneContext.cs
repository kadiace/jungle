using System.Collections.Generic;

using UnityEngine;

public class rlacjfghks95_GameSceneContext : MonoBehaviour
{
    private const float NormalCameraDistance = 10f;
    private const float BossCameraDistance = 20f;
    private const string BossLinkedSamAId = "sam_004";
    private const string BossLinkedSamBId = "sam_007";

    [SerializeField] private GameObject bossUi;
    [SerializeField] private GameObject uiMenu;
    [SerializeField] private GameObject clearUi;
    [SerializeField] private GameObject gameOverUi;

    [SerializeField] private rlacjfghks95_PlayerController _player;
    [SerializeField] private rlacjfghks95_BossController _boss;
    [SerializeField] private rlacjfghks95_CameraController _cameraController;
    [SerializeField] private Transform enemyRoot;
    [SerializeField] private Transform samRoot;

    private bool _isGameEnded;

    private void Start()
    {
        Time.timeScale = 1f;
        rlacjfghks95_Managers.Input.SetMode(rlacjfghks95_Define.InputMode.Player);
        _player = FindFirstObjectByType<rlacjfghks95_PlayerController>();
        _boss = FindFirstObjectByType<rlacjfghks95_BossController>();
        _cameraController = FindFirstObjectByType<rlacjfghks95_CameraController>();
        if (enemyRoot == null)
            enemyRoot = GameObject.Find("Enemys").transform;

        if (samRoot == null)
            samRoot = GameObject.Find("SAMs").transform;

        LoadSavedGameState();

        bossUi.SetActive(false);
        uiMenu.SetActive(false);
        clearUi.SetActive(false);
        gameOverUi.SetActive(false);
        Debug.Log("[rlacjfghks95_GameSceneContext] Game scene initialized.");
    }

    public void SaveCurrentGameState()
    {
        rlacjfghks95_GameSaveData data = rlacjfghks95_Managers.Data.LoadGame();
        data.playerPosition = _player.transform.position;

        Dictionary<string, rlacjfghks95_EnemyController> activeEnemies = new();
        foreach (rlacjfghks95_EnemyController enemyController in FindObjectsByType<rlacjfghks95_EnemyController>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (!string.IsNullOrEmpty(enemyController.SaveId))
                activeEnemies[enemyController.SaveId] = enemyController;
        }

        Dictionary<string, rlacjfghks95_SAMController> activeSams = new();
        foreach (rlacjfghks95_SAMController sam in FindObjectsByType<rlacjfghks95_SAMController>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (!string.IsNullOrEmpty(sam.SaveId))
                activeSams[sam.SaveId] = sam;
        }

        foreach (rlacjfghks95_EnemySaveData enemy in data.enemies)
        {
            if (activeEnemies.TryGetValue(enemy.id, out rlacjfghks95_EnemyController enemyController) && !enemyController.IsDead)
            {
                enemy.position = enemyController.transform.position;
                enemy.removed = false;
                continue;
            }

            if (activeSams.TryGetValue(enemy.id, out rlacjfghks95_SAMController sam) && !sam.IsDead)
            {
                enemy.position = sam.transform.position;
                enemy.removed = false;
                continue;
            }

            enemy.removed = true;
        }

        rlacjfghks95_Managers.Data.SaveGame(data);
    }

    private void LoadSavedGameState()
    {
        rlacjfghks95_GameSaveData data = rlacjfghks95_Managers.Data.LoadGame();
        _player.TeleportToSavedPosition(data.playerPosition);
        PlaceSavedEnemies(data);
    }

    private void PlaceSavedEnemies(rlacjfghks95_GameSaveData data)
    {
        foreach (rlacjfghks95_EnemyController enemy in enemyRoot.GetComponentsInChildren<rlacjfghks95_EnemyController>())
        {
            enemy.gameObject.SetActive(false);
            Destroy(enemy.gameObject);
        }

        foreach (rlacjfghks95_SAMController sam in samRoot.GetComponentsInChildren<rlacjfghks95_SAMController>())
        {
            sam.gameObject.SetActive(false);
            Destroy(sam.gameObject);
        }

        Dictionary<string, rlacjfghks95_SAMController> spawnedSams = new();
        foreach (rlacjfghks95_EnemySaveData enemy in data.enemies)
        {
            if (enemy.removed)
                continue;

            Transform parent = enemy.prefab == "Prefabs/SAM" ? samRoot : enemyRoot;
            GameObject enemyObject = rlacjfghks95_Managers.Resource.Instantiate(enemy.prefab, parent);
            enemyObject.transform.position = enemy.position;

            if (enemyObject.TryGetComponent(out rlacjfghks95_EnemyController enemyController))
                enemyController.SetSaveId(enemy.id);

            if (enemyObject.TryGetComponent(out rlacjfghks95_SAMController sam))
            {
                sam.SetSaveId(enemy.id);
                spawnedSams[enemy.id] = sam;
            }
        }

        spawnedSams.TryGetValue(BossLinkedSamAId, out rlacjfghks95_SAMController linkedSamA);
        spawnedSams.TryGetValue(BossLinkedSamBId, out rlacjfghks95_SAMController linkedSamB);
        _boss.SetLinkedSams(linkedSamA, linkedSamB);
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
