using UnityEngine;

public class rlacjfghks95_TargetController : MonoBehaviour
{
    private const int ExplosionDamageMultiplier = 3;

    [SerializeField] private rlacjfghks95_BossController boss;

    public void SetBoss(rlacjfghks95_BossController targetBoss)
    {
        boss = targetBoss;
    }

    private void OnTriggerEnter(Collider other)
    {
        ApplyAdditionalExplosionDamage(other);
    }

    private void OnTriggerStay(Collider other)
    {
        ApplyAdditionalExplosionDamage(other);
    }

    private void ApplyAdditionalExplosionDamage(Collider other)
    {
        if (boss == null)
            return;

        rlacjfghks95_ExplosionController explosion = other.GetComponentInParent<rlacjfghks95_ExplosionController>();
        if (explosion == null)
            return;

        boss.TakeTargetExplosionDamage(explosion, ExplosionDamageMultiplier);
    }
}
