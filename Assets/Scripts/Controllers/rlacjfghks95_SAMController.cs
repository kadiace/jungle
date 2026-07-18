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
    private float _fireCooldownRemaining;

    private void Awake()
    {
        SetHp(CurrentHp, MaxHp);
        _player = FindFirstObjectByType<rlacjfghks95_PlayerController>();
    }

    private void Update()
    {
        if (_fireCooldownRemaining > 0f)
            _fireCooldownRemaining -= Time.deltaTime;

        if (_player == null)
            _player = FindFirstObjectByType<rlacjfghks95_PlayerController>();

        if (_player == null || _fireCooldownRemaining > 0f)
            return;

        Debug.Log("Cool down");
        Vector3 targetPosition = _player.transform.position;
        if (targetPosition.y < targetMinY)
            return;

        Debug.Log($"target y pass {targetPosition.y}");
        Vector3 toTarget = targetPosition - transform.position;
        if (toTarget.sqrMagnitude >= detectionRange * detectionRange)
            return;

        Debug.Log($"target dist pass {toTarget.sqrMagnitude} > {detectionRange * detectionRange}");
        Fire((targetPosition - launchPoint.position).normalized);
    }

    private void Fire(Vector3 direction)
    {
        Vector3 firePosition = launchPoint.position + direction * missileSpawnOffset;
        GameObject missileObject = rlacjfghks95_Managers.Resource.Instantiate(MissilePrefabPath);
        missileObject.transform.SetPositionAndRotation(firePosition, Quaternion.LookRotation(direction, Vector3.up));
        _fireCooldownRemaining = fireCooldown;
    }
}
