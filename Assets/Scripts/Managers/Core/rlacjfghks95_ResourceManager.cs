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
        if (prefab.GetComponent<rlacjfghks95_Poolable>() != null)
            return rlacjfghks95_Managers.Pool.Pop(path, parent);

        return Object.Instantiate(prefab, parent);
    }

    public void Destroy(GameObject target)
    {
        if (target.GetComponent<rlacjfghks95_Poolable>() != null)
        {
            rlacjfghks95_Managers.Pool.Push(target);
            return;
        }

        Object.Destroy(target);
    }
}
