using UnityEngine;

public class rlacjfghks95_EnemyController : rlacjfghks95_Combatant
{
    private const string BulletPrefabPath = "Prefabs/Bullet";

    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float attackRange = 5f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float fireCooldown = 3f;
    [SerializeField] private float bulletSpawnOffset = 1.2f;
    [SerializeField] private float bulletSpawnHeight = 0.5f;

    private rlacjfghks95_PlayerController _player;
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

        if (_player == null)
            return;

        Vector3 toPlayer = _player.transform.position - transform.position;
        toPlayer.y = 0f;
        float distanceSqr = toPlayer.sqrMagnitude;

        if (distanceSqr > detectionRange * detectionRange || distanceSqr < 0.01f)
            return;

        Vector3 direction = toPlayer.normalized;
        transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

        if (distanceSqr <= attackRange * attackRange)
        {
            if (_fireCooldownRemaining <= 0f)
                Fire(direction);

            return;
        }

        transform.position += direction * (moveSpeed * Time.deltaTime);
    }

    private void Fire(Vector3 direction)
    {
        Vector3 firePosition = transform.position + Vector3.up * bulletSpawnHeight + direction * bulletSpawnOffset;
        GameObject bulletObject = rlacjfghks95_Managers.Resource.Instantiate(BulletPrefabPath);
        bulletObject.transform.SetPositionAndRotation(firePosition, Quaternion.LookRotation(direction, Vector3.up));
        bulletObject.GetComponent<rlacjfghks95_BulletController>().Launch(direction);
        _fireCooldownRemaining = fireCooldown;
    }
}
