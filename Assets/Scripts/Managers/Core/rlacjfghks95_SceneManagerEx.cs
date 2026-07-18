using UnityEngine.SceneManagement;

public class rlacjfghks95_SceneManagerEx
{
    public rlacjfghks95_Define.Scene PendingScene { get; private set; } = rlacjfghks95_Define.Scene.Unknown;
    public rlacjfghks95_Define.Scene CurrentScene => ParseScene(SceneManager.GetActiveScene().name);

    public void Init()
    {
        PendingScene = CurrentScene;
    }

    public void ReloadCurrentScene()
    {
        Load(CurrentScene);
    }

    public void Load(rlacjfghks95_Define.Scene scene)
    {
        PendingScene = scene;
        SceneManager.LoadScene(ToSceneName(scene));
    }

    public bool IsCurrentScene(rlacjfghks95_Define.Scene scene)
    {
        return CurrentScene == scene;
    }

    private static string ToSceneName(rlacjfghks95_Define.Scene scene)
    {
        return scene.ToString();
    }

    private static rlacjfghks95_Define.Scene ParseScene(string sceneName)
    {
        if (System.Enum.TryParse(sceneName, out rlacjfghks95_Define.Scene scene))
            return scene;

        return rlacjfghks95_Define.Scene.Unknown;
    }
}
