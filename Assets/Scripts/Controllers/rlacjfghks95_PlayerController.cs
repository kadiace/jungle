using System.Collections;
using System.Collections.Generic;

using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class rlacjfghks95_PlayerController : rlacjfghks95_Combatant
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpVelocity = 6f;
    [SerializeField] private float dashForce = 8f;
    [SerializeField] private float dashUpwardForce = 1f;
    [SerializeField] private float dashCooldown = 0.35f;
    [SerializeField] private float fireCooldown = 1f;
    [SerializeField] private float groundCheckDistance = 0.12f;
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private rlacjfghks95_CameraController cameraController;
    [SerializeField] private Transform rotationAxis;
    [SerializeField] private Transform weapon;

    private static readonly Vector3 DefaultWeaponPosition = new(0.66f, 0.2f, 0f);
    private static readonly Vector3 DefaultWeaponRotation = new(90f, 0f, 0f);
    private static readonly Vector3 AttackWeaponPosition = new(0f, 0f, 1.7f);
    private static readonly Vector3 ChargeStartPosition = new(0f, 1.7f, 0f);
    private static readonly Vector3 ChargeEndPosition = new(0f, 1.25f, 0f);
    private static readonly Vector3 ChargeStartScale = new(1f, 1f, 1f);
    private static readonly Vector3 ChargeEndScale = new(0.5f, 0.5f, 0.5f);
    private static readonly Vector3 FirstSwingStartRotation = new(-30f, -30f, 0f);
    private static readonly Vector3 FirstSwingEndRotation = new(10f, 30f, 0f);
    private static readonly Vector3 SecondSwingStartRotation = new(0f, 60f, 0f);
    private static readonly Vector3 SecondSwingEndRotation = new(0f, -40f, 0f);
    private const float SwingSegmentDuration = 0.12f;
    private const float WeaponHoldDuration = 1f;
    private const float AttackCooldown = 0.5f;
    private const float MaxChargeDuration = 3f;

    private Rigidbody _rigidbody;
    private CapsuleCollider _collider;
    private Vector3 _moveDirection;
    private float _dashCooldownRemaining;
    private float _attackCooldownRemaining;
    private float _fireCooldownRemaining;
    private float _chargeDuration;
    private Transform _charge;
    private Coroutine _swingRoutine;
    private Collider[] _weaponColliders;
    private readonly HashSet<rlacjfghks95_Combatant> _swingDamagedCombatants = new();
    private readonly Collider[] _groundHits = new Collider[8];
    private readonly Collider[] _weaponHitHits = new Collider[16];

    private void Awake()
    {
        SetHp(CurrentHp, MaxHp);
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<CapsuleCollider>();
        _rigidbody.freezeRotation = true;
        _weaponColliders = weapon.GetComponentsInChildren<Collider>();
    }

    public void TeleportToSavedPosition(Vector3 position)
    {
        transform.position = position;
        _rigidbody.linearVelocity = Vector3.zero;
        _moveDirection = Vector3.zero;
    }

    public void SetSavedHp(int currentHp)
    {
        SetHp(currentHp, MaxHp);
    }

    private void Update()
    {
        if (IsDead)
            return;

        Vector2 move = rlacjfghks95_Managers.Input.ReadMove();
        _moveDirection = cameraController.ReadMoveDirection(move);

        if (_moveDirection.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(_moveDirection, Vector3.up);

        if (rlacjfghks95_Managers.Input.WasJumpPressedThisFrame() && IsGrounded())
            Jump();

        if (rlacjfghks95_Managers.Input.WasDashPressedThisFrame() && _dashCooldownRemaining <= 0f)
            Dash();

        if (rlacjfghks95_Managers.Input.WasAttackPressedThisFrame() && _attackCooldownRemaining <= 0f)
            StartSwingWeapon();

        if (rlacjfghks95_Managers.Input.WasBazookaChargeStartedThisFrame() && _fireCooldownRemaining <= 0f)
            StartBazookaCharge();

        if (_charge != null && rlacjfghks95_Managers.Input.IsBazookaChargeHeld())
            UpdateBazookaCharge();

        if (_charge != null && rlacjfghks95_Managers.Input.WasBazookaChargeReleasedThisFrame())
            FireBazooka();

        if (_dashCooldownRemaining > 0f)
            _dashCooldownRemaining -= Time.deltaTime;

        if (_attackCooldownRemaining > 0f)
            _attackCooldownRemaining -= Time.deltaTime;

        if (_fireCooldownRemaining > 0f)
            _fireCooldownRemaining -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if (IsDead)
            return;

        Vector3 velocity = _rigidbody.linearVelocity;
        Vector3 horizontalVelocity = _moveDirection * moveSpeed;
        _rigidbody.linearVelocity = new Vector3(horizontalVelocity.x, velocity.y, horizontalVelocity.z);
    }

    private void Jump()
    {
        Vector3 velocity = _rigidbody.linearVelocity;
        _rigidbody.linearVelocity = new Vector3(velocity.x, jumpVelocity, velocity.z);
    }

    private void Dash()
    {
        Vector3 dashDirection = _moveDirection.sqrMagnitude > 0.01f ? _moveDirection : transform.forward;
        dashDirection.y = 0f;
        dashDirection.Normalize();
        _rigidbody.AddForce(dashDirection * dashForce + Vector3.up * dashUpwardForce, ForceMode.VelocityChange);
        _dashCooldownRemaining = dashCooldown;
    }

    private void StartSwingWeapon()
    {
        if (_charge != null)
            return;

        if (_swingRoutine != null)
            StopCoroutine(_swingRoutine);

        _attackCooldownRemaining = AttackCooldown;
        _swingRoutine = StartCoroutine(SwingWeapon());
    }

    private void StartBazookaCharge()
    {
        StopSwingWeapon();
        weapon.localPosition = DefaultWeaponPosition;
        weapon.localEulerAngles = DefaultWeaponRotation;
        _chargeDuration = 0f;

        if (_charge != null)
            rlacjfghks95_Managers.Resource.Destroy(_charge.gameObject);

        GameObject chargeObject = rlacjfghks95_Managers.Resource.Instantiate("Prefabs/Charge", weapon);
        _charge = chargeObject.transform;
        _charge.localPosition = ChargeStartPosition;
        _charge.localRotation = Quaternion.identity;
        _charge.localScale = Vector3.zero;
    }

    private void UpdateBazookaCharge()
    {
        _chargeDuration = Mathf.Min(_chargeDuration + Time.deltaTime, MaxChargeDuration);
        float chargeRatio = _chargeDuration / MaxChargeDuration;
        _charge.localPosition = Vector3.Lerp(ChargeStartPosition, ChargeEndPosition, chargeRatio);
        _charge.localScale = Vector3.Lerp(ChargeStartScale, ChargeEndScale, chargeRatio);
    }

    private void FireBazooka()
    {
        Vector3 fireDirection = weapon.up;
        Vector3 firePosition = weapon.position + fireDirection * 1.7f;
        float chargeDuration = _chargeDuration;

        rlacjfghks95_Managers.Resource.Destroy(_charge.gameObject);
        _charge = null;
        _chargeDuration = 0f;

        GameObject shellObject = rlacjfghks95_Managers.Resource.Instantiate("Prefabs/Shell");
        shellObject.transform.SetPositionAndRotation(firePosition, Quaternion.LookRotation(fireDirection, Vector3.up));
        shellObject.GetComponent<rlacjfghks95_ShellController>().Launch(fireDirection, chargeDuration);
        _fireCooldownRemaining = fireCooldown;
    }

    private void StopSwingWeapon()
    {
        if (_swingRoutine == null)
            return;

        StopCoroutine(_swingRoutine);
        _swingRoutine = null;
        cameraController.SetRotationAxisFollowEnabled(true);
    }

    private IEnumerator SwingWeapon()
    {
        cameraController.SetRotationAxisFollowEnabled(false);
        weapon.localPosition = AttackWeaponPosition;
        weapon.localEulerAngles = DefaultWeaponRotation;
        _swingDamagedCombatants.Clear();

        if (Random.value < 0.5f)
            yield return RotateAxis(FirstSwingStartRotation, FirstSwingEndRotation);
        else
            yield return RotateAxis(SecondSwingStartRotation, SecondSwingEndRotation);

        weapon.localEulerAngles = DefaultWeaponRotation;

        yield return new WaitForSeconds(WeaponHoldDuration);

        weapon.localPosition = DefaultWeaponPosition;
        weapon.localEulerAngles = DefaultWeaponRotation;
        cameraController.SetRotationAxisFollowEnabled(true);
        _swingRoutine = null;
    }

    private IEnumerator RotateAxis(Vector3 fromRotation, Vector3 toRotation)
    {
        float elapsed = 0f;
        Quaternion from = Quaternion.Euler(fromRotation);
        Quaternion to = Quaternion.Euler(toRotation);

        while (elapsed < SwingSegmentDuration)
        {
            elapsed += Time.deltaTime;
            rotationAxis.localRotation = Quaternion.Slerp(from, to, elapsed / SwingSegmentDuration);
            DamageSwingOverlaps();
            yield return null;
        }

        rotationAxis.localRotation = to;
        DamageSwingOverlaps();
    }

    private void DamageSwingOverlaps()
    {
        foreach (Collider weaponCollider in _weaponColliders)
        {
            Bounds bounds = weaponCollider.bounds;
            int hitCount = Physics.OverlapBoxNonAlloc(bounds.center, bounds.extents, _weaponHitHits, Quaternion.identity, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < hitCount; i++)
            {
                rlacjfghks95_Combatant combatant = _weaponHitHits[i].GetComponentInParent<rlacjfghks95_Combatant>();
                if (combatant == null || combatant == this)
                    continue;

                if (!_swingDamagedCombatants.Add(combatant))
                    continue;

                combatant.TakeDamage(1);
            }
        }
    }

    private bool IsGrounded()
    {
        float radius = _collider.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.z) * 0.95f;
        float halfHeight = Mathf.Max(_collider.height * transform.lossyScale.y * 0.5f, radius);
        Vector3 center = transform.TransformPoint(_collider.center);
        Vector3 sphereCenter = center + Vector3.down * (halfHeight - radius + groundCheckDistance);

        int hitCount = Physics.OverlapSphereNonAlloc(sphereCenter, radius, _groundHits, groundMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hitCount; i++)
        {
            if (_groundHits[i] != _collider)
                return true;
        }

        return false;
    }
}
