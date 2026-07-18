using UnityEngine;

public class rlacjfghks95_SAMController : rlacjfghks95_Combatant
{
    private const string MissilePrefabPath = "Prefabs/Missile";

    [SerializeField] private Transform launchPoint;
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float targetMinY = 20f;
    [SerializeField] private float fireCooldown = 1.5f;
    [SerializeField] private float missileSpawnOffset = 1.5f;

    private rlacjfghks95_PlayerController _player;
    private rlacjfghks95_MissileController _activeMissile;
    private float _fireCooldownRemaining;

    public string SaveId { get; private set; }

    public void SetSaveId(string saveId)
    {
        SaveId = saveId;
    }

    private void Awake()
    {
        SetHp(CurrentHp, MaxHp);
        _player = FindFirstObjectByType<rlacjfghks95_PlayerController>();
    }

    private void Update()
    {
        if (IsDead)
            return;

        if (_fireCooldownRemaining > 0f)
            _fireCooldownRemaining -= Time.deltaTime;

        if (_player == null)
            _player = FindFirstObjectByType<rlacjfghks95_PlayerController>();

        if (_player == null || _activeMissile != null || _fireCooldownRemaining > 0f)
            return;

        Vector3 targetPosition = _player.transform.position;
        if (targetPosition.y < targetMinY)
            return;

        Vector3 toTarget = targetPosition - transform.position;
        if (toTarget.sqrMagnitude >= detectionRange * detectionRange)
            return;

        Vector3 lookDirection = toTarget;
        lookDirection.y = 0f;
        if (lookDirection.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(lookDirection.normalized, Vector3.up);

        Fire((targetPosition - launchPoint.position).normalized);
    }

    private void Fire(Vector3 direction)
    {
        Vector3 firePosition = launchPoint.position + direction * missileSpawnOffset;
        GameObject missileObject = rlacjfghks95_Managers.Resource.Instantiate(MissilePrefabPath);
        missileObject.transform.SetPositionAndRotation(firePosition, Quaternion.LookRotation(direction, Vector3.up));
        _activeMissile = missileObject.GetComponent<rlacjfghks95_MissileController>();
        _activeMissile.SetOwner(this);
        _fireCooldownRemaining = fireCooldown;
    }

    public void ClearActiveMissile(rlacjfghks95_MissileController missile)
    {
        if (_activeMissile == missile)
            _activeMissile = null;
    }
}
