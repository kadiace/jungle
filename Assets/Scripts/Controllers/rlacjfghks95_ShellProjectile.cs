using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class rlacjfghks95_ShellProjectile : MonoBehaviour
{
    private const float LifeTime = 5f;

    private Vector3 _direction;
    private float _speed;
    private float _lifeRemaining;

    public void Launch(Vector3 direction, float speed)
    {
        _direction = direction.normalized;
        _speed = speed;
        _lifeRemaining = LifeTime;
    }

    private void Update()
    {
        transform.position += _direction * (_speed * Time.deltaTime);
        _lifeRemaining -= Time.deltaTime;

        if (_lifeRemaining <= 0f)
            rlacjfghks95_Managers.Resource.Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        rlacjfghks95_Managers.Resource.Destroy(gameObject);
    }
}
