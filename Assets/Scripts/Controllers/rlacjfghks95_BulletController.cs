using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(Rigidbody))]
public class rlacjfghks95_BulletController : MonoBehaviour
{
    private const float Speed = 12f;
    private const float LifeTime = 5f;
    private const int Damage = 1;

    private Vector3 _direction;
    private float _lifeRemaining;

    public void Launch(Vector3 direction)
    {
        _direction = direction.normalized;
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
        rlacjfghks95_PlayerController player = other.GetComponentInParent<rlacjfghks95_PlayerController>();
        if (player == null)
            return;

        player.TakeDamage(Damage);
        rlacjfghks95_Managers.Resource.Destroy(gameObject);
    }
}
