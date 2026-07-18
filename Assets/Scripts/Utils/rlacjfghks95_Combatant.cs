using UnityEngine;

public abstract class rlacjfghks95_Combatant : MonoBehaviour
{
    [SerializeField] private int _currentHp = 1;
    [SerializeField] private int _maxHp = 1;

    public int CurrentHp => _currentHp;
    public int MaxHp => _maxHp;
    public bool IsDead => _currentHp == 0;
    public event System.Action<int, int> HpChanged;

    private bool _isDestroyScheduled;

    protected void SetHp(int currentHp, int maxHp)
    {
        _maxHp = Mathf.Max(0, maxHp);
        _currentHp = Mathf.Clamp(currentHp, 0, _maxHp);
        _isDestroyScheduled = IsDead;
        HpChanged?.Invoke(_currentHp, _maxHp);
    }

    public void TakeDamage(int damage)
    {
        if (IsDead)
            return;

        _currentHp = Mathf.Max(0, _currentHp - damage);
        HpChanged?.Invoke(_currentHp, _maxHp);

        if (IsDead && !_isDestroyScheduled)
        {
            _isDestroyScheduled = true;
            Invoke(nameof(DestroySelf), 1f);
        }
    }

    private void DestroySelf()
    {
        rlacjfghks95_Managers.Resource.Destroy(gameObject);
    }
}
