using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class rlacjfghks95_ShellController : MonoBehaviour
{
    private const float LifeTime = 5f;
    private const float Speed = 64f;

    private Vector3 _direction;
    private float _lifeRemaining;
    private float _chargeDuration;

    public void Launch(Vector3 direction, float chargeDuration)
    {
        _direction = direction.normalized;
        _chargeDuration = chargeDuration;
        _lifeRemaining = LifeTime;
    }

    private void Update()
    {
        transform.position += _direction * (Speed * Time.deltaTime);
        _lifeRemaining -= Time.deltaTime;

        if (_lifeRemaining <= 0f)
            rlacjfghks95_Managers.Resource.Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Explosion"))
            return;
        GameObject explosionObject = rlacjfghks95_Managers.Resource.Instantiate("Prefabs/Explosion");
        explosionObject.transform.position = transform.position;
        explosionObject.GetComponent<rlacjfghks95_ExplosionController>().Play(_chargeDuration);
        rlacjfghks95_Managers.Resource.Destroy(gameObject);
    }
}
