using UnityEngine;

public static class rlacjfghks95_AppBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        rlacjfghks95_Managers.EnsureExists();
    }
}
