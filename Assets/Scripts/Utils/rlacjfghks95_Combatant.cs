using UnityEngine;

public abstract class rlacjfghks95_Combatant : MonoBehaviour
{
    [SerializeField] private int _currentHp = 1;
    [SerializeField] private int _maxHp = 1;

    public int CurrentHp => _currentHp;
    public int MaxHp => _maxHp;

    protected void SetHp(int currentHp, int maxHp)
    {
        _maxHp = Mathf.Max(0, maxHp);
        _currentHp = Mathf.Clamp(currentHp, 0, _maxHp);
    }
}
