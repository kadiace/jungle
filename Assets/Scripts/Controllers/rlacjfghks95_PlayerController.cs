using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class rlacjfghks95_PlayerController : rlacjfghks95_Combatant
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpVelocity = 6f;
    [SerializeField] private float dashForce = 8f;
    [SerializeField] private float dashCooldown = 0.35f;
    [SerializeField] private float groundCheckDistance = 0.12f;
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private rlacjfghks95_CameraController cameraController;

    private Rigidbody _rigidbody;
    private CapsuleCollider _collider;
    private Vector3 _moveDirection;
    private float _dashCooldownRemaining;
    private readonly Collider[] _groundHits = new Collider[8];

    private void Awake()
    {
        SetHp(CurrentHp, MaxHp);
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<CapsuleCollider>();
        _rigidbody.freezeRotation = true;
    }

    private void Update()
    {
        Vector2 move = rlacjfghks95_Managers.Input.ReadMove();
        _moveDirection = cameraController.ReadMoveDirection(move);

        if (_moveDirection.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(_moveDirection, Vector3.up);

        if (rlacjfghks95_Managers.Input.WasJumpPressedThisFrame() && IsGrounded())
            Jump();

        if (rlacjfghks95_Managers.Input.WasDashPressedThisFrame() && _dashCooldownRemaining <= 0f)
            Dash();

        if (_dashCooldownRemaining > 0f)
            _dashCooldownRemaining -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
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
        _rigidbody.AddForce(dashDirection * dashForce, ForceMode.VelocityChange);
        _dashCooldownRemaining = dashCooldown;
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
