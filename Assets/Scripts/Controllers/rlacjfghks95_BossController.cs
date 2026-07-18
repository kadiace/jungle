using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class rlacjfghks95_BossController : rlacjfghks95_Combatant
{
    private const int BossMaxHp = 30;
    private const string TargetPrefabPath = "Prefabs/Target";
    private const float TargetLifetime = 6f;
    private static readonly Vector3 TargetSpawnMin = new(10.05f, 11.5f, -8.5f);
    private static readonly Vector3 TargetSpawnMax = new(10.05f, 28.5f, 8.5f);

    [SerializeField] private rlacjfghks95_SAMController linkedSamA;
    [SerializeField] private rlacjfghks95_SAMController linkedSamB;

    private bool _wasLinkedSamADead;
    private bool _wasLinkedSamBDead;
    private readonly HashSet<rlacjfghks95_ExplosionController> _targetDamagedExplosions = new();

    public void SetLinkedSams(rlacjfghks95_SAMController samA, rlacjfghks95_SAMController samB)
    {
        linkedSamA = samA;
        linkedSamB = samB;
        _wasLinkedSamADead = linkedSamA != null && linkedSamA.IsDead;
        _wasLinkedSamBDead = linkedSamB != null && linkedSamB.IsDead;
    }

    private void Awake()
    {
        SetHp(BossMaxHp, BossMaxHp);
        _wasLinkedSamADead = linkedSamA != null && linkedSamA.IsDead;
        _wasLinkedSamBDead = linkedSamB != null && linkedSamB.IsDead;
    }

    private void Update()
    {
        CheckLinkedSam(linkedSamA, ref _wasLinkedSamADead);
        CheckLinkedSam(linkedSamB, ref _wasLinkedSamBDead);
    }

    private void CheckLinkedSam(rlacjfghks95_SAMController linkedSam, ref bool wasDead)
    {
        if (linkedSam == null)
            return;

        if (!wasDead && linkedSam.IsDead)
            SpawnTemporaryTarget();

        wasDead = linkedSam.IsDead;
    }

    private void SpawnTemporaryTarget()
    {
        GameObject target = rlacjfghks95_Managers.Resource.Instantiate(TargetPrefabPath, transform);
        target.transform.localPosition = new Vector3(
            TargetSpawnMin.x,
            Random.Range(TargetSpawnMin.y, TargetSpawnMax.y),
            Random.Range(TargetSpawnMin.z, TargetSpawnMax.z));
        target.GetComponent<rlacjfghks95_TargetController>().SetBoss(this);
        StartCoroutine(DestroyTargetAfterLifetime(target));
    }

    private IEnumerator DestroyTargetAfterLifetime(GameObject target)
    {
        yield return new WaitForSeconds(TargetLifetime);

        if (target != null)
            rlacjfghks95_Managers.Resource.Destroy(target);
    }

    public void TakeTargetExplosionDamage(rlacjfghks95_ExplosionController explosion, int damageMultiplier)
    {
        if (explosion == null || !_targetDamagedExplosions.Add(explosion))
            return;

        TakeDamage(explosion.Damage * (damageMultiplier - 1));
    }
}
