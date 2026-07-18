using UnityEngine;

public class rlacjfghks95_ResourceManager
{
    public T Load<T>(string path) where T : Object
    {
        return Resources.Load<T>(path);
    }

    public GameObject Instantiate(string path, Transform parent = null)
    {
        GameObject prefab = Load<GameObject>(path);
        return Object.Instantiate(prefab, parent);
    }

    public void Destroy(GameObject target)
    {
        Object.Destroy(target);
    }
}
