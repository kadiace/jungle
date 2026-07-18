using UnityEngine;
using UnityEngine.UI;

public class rlacjfghks95_BossController : rlacjfghks95_Combatant
{
    private const int BossMaxHp = 30;

    [SerializeField] private Slider hpBar;

    private void Awake()
    {
        SetHp(BossMaxHp, BossMaxHp);
        UpdateHpBar(CurrentHp, MaxHp);
    }

    private void OnEnable()
    {
        HpChanged += UpdateHpBar;
        UpdateHpBar(CurrentHp, MaxHp);
    }

    private void OnDisable()
    {
        HpChanged -= UpdateHpBar;
    }

    private void UpdateHpBar(int currentHp, int maxHp)
    {
        if (hpBar == null)
            return;

        hpBar.minValue = 0f;
        hpBar.maxValue = maxHp;
        hpBar.value = currentHp;
    }
}
