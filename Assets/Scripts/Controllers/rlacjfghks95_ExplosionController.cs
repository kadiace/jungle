using System.Collections.Generic;

using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(Rigidbody))]
public class rlacjfghks95_ExplosionController : MonoBehaviour
{
    private const float ExpansionDuration = 0.5f;
    private const float MinChargeDuration = 0f;
    private const float MaxChargeDuration = 3f;
    private const float MinScale = 5f;
    private const float MaxScale = 10f;

    private readonly HashSet<Collider> _affectedColliders = new();
    private readonly HashSet<rlacjfghks95_Combatant> _damagedCombatants = new();
    private float _elapsed;
    private float _targetScale;
    private int _damage;

    public int Damage => _damage;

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

        rlacjfghks95_Combatant combatant = other.GetComponentInParent<rlacjfghks95_Combatant>();
        if (combatant != null && combatant.GetComponent<rlacjfghks95_PlayerController>() == null && _damagedCombatants.Add(combatant))
            combatant.TakeDamage(_damage);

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
}
