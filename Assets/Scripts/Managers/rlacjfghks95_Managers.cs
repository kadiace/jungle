using UnityEngine;

public class rlacjfghks95_Managers : MonoBehaviour
{
    private static rlacjfghks95_Managers _instance;

    private readonly rlacjfghks95_ResourceManager _resourceManager = new();
    private readonly rlacjfghks95_PoolManager _poolManager = new();
    private readonly rlacjfghks95_DataManager _dataManager = new();
    private readonly rlacjfghks95_InputManager _inputManager = new();
    private readonly rlacjfghks95_SceneManagerEx _sceneManager = new();

    private static rlacjfghks95_Managers Instance
    {
        get
        {
            EnsureExists();
            return _instance;
        }
    }

    public static rlacjfghks95_ResourceManager Resource => Instance._resourceManager;
    public static rlacjfghks95_PoolManager Pool => Instance._poolManager;
    public static rlacjfghks95_DataManager Data => Instance._dataManager;
    public static rlacjfghks95_InputManager Input => Instance._inputManager;
    public static rlacjfghks95_SceneManagerEx Scene => Instance._sceneManager;

    public static void EnsureExists()
    {
        if (_instance != null)
            return;

        rlacjfghks95_Managers existing = FindAnyObjectByType<rlacjfghks95_Managers>();
        if (existing != null)
        {
            _instance = existing;
            return;
        }

        GameObject go = GameObject.Find("@App");
        if (go == null)
            go = new GameObject("@App");

        rlacjfghks95_Managers managers = go.GetComponent<rlacjfghks95_Managers>();
        if (managers == null)
            managers = go.AddComponent<rlacjfghks95_Managers>();

        _instance = managers;
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
        _poolManager.Init(transform);
        _dataManager.Init();
        _inputManager.Init();
        _sceneManager.Init();
    }
}
