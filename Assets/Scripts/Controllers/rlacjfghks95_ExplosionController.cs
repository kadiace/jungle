using System.Collections.Generic;

using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(Rigidbody))]
public class rlacjfghks95_ExplosionController : MonoBehaviour
{
    private const float ExpansionDuration = 0.5f;
    private const float MinChargeDuration = 0f;
    private const float MaxChargeDuration = 3f;
    private const float MinScale = 6f;
    private const float MaxScale = 12f;
    private const int WeakTargetDamageMultiplier = 3;

    private readonly HashSet<Collider> _affectedColliders = new();
    private readonly Dictionary<rlacjfghks95_Combatant, int> _appliedDamageByCombatant = new();
    private float _elapsed;
    private float _targetScale;
    private int _damage;

    public void Play(float chargeDuration)
    {
        float clampedCharge = Mathf.Clamp(chargeDuration, MinChargeDuration, MaxChargeDuration);
        _targetScale = Mathf.Lerp(MinScale, MaxScale, clampedCharge / MaxChargeDuration);
        _damage = Mathf.Clamp(Mathf.FloorToInt(clampedCharge) + 1, 1, 3);
        transform.localScale = Vector3.zero;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float ratio = Mathf.Clamp01(_elapsed / ExpansionDuration);
        transform.localScale = Vector3.one * Mathf.Lerp(0f, _targetScale, ratio);

        if (ratio >= 1f)
            rlacjfghks95_Managers.Resource.Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        ApplyExplosionEffect(other);
    }

    private void OnTriggerStay(Collider other)
    {
        ApplyExplosionEffect(other);
    }

    private void ApplyExplosionEffect(Collider other)
    {
        if (!_affectedColliders.Add(other))
            return;

        ApplyDamage(other);

        if (!other.attachedRigidbody || other.attachedRigidbody.isKinematic)
            return;

        Vector3 closestPoint = other.ClosestPoint(transform.position);
        Vector3 forceDirection = closestPoint - transform.position;
        if (forceDirection.sqrMagnitude < 0.01f)
            forceDirection = other.transform.position - transform.position;

        if (forceDirection.sqrMagnitude < 0.01f)
            forceDirection = Vector3.up;

        forceDirection.Normalize();
        other.attachedRigidbody.AddForce(forceDirection * _targetScale, ForceMode.VelocityChange);
    }

    private void ApplyDamage(Collider other)
    {
        rlacjfghks95_Combatant combatant = other.GetComponentInParent<rlacjfghks95_Combatant>();
        if (combatant == null || combatant.GetComponent<rlacjfghks95_PlayerController>() != null)
            return;

        int damage = _damage;
        rlacjfghks95_TargetController target = other.GetComponentInParent<rlacjfghks95_TargetController>();
        if (target != null && target.Boss == combatant)
            damage *= WeakTargetDamageMultiplier;

        _appliedDamageByCombatant.TryGetValue(combatant, out int appliedDamage);
        if (appliedDamage >= damage)
            return;

        combatant.TakeDamage(damage - appliedDamage);
        _appliedDamageByCombatant[combatant] = damage;
    }
}
