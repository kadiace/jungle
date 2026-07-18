using UnityEngine;

public class rlacjfghks95_MissileController : rlacjfghks95_Combatant
{
    private const float Speed = 3f;

    private rlacjfghks95_PlayerController _target;

    private void OnEnable()
    {
        SetHp(CurrentHp, MaxHp);
        _target = FindFirstObjectByType<rlacjfghks95_PlayerController>();
    }

    private void Update()
    {
        if (_target == null)
            _target = FindFirstObjectByType<rlacjfghks95_PlayerController>();

        if (_target != null)
        {
            Vector3 direction = (_target.transform.position - transform.position).normalized;
            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }

        transform.position += transform.forward * (Speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        rlacjfghks95_PlayerController player = other.GetComponentInParent<rlacjfghks95_PlayerController>();
        if (player != null && other.transform == player.transform)
            player.TakeDamage(1);

        rlacjfghks95_EnemyController enemy = other.GetComponentInParent<rlacjfghks95_EnemyController>();
        if (enemy != null)
            enemy.TakeDamage(1);

        rlacjfghks95_Managers.Resource.Destroy(gameObject);
    }
}
