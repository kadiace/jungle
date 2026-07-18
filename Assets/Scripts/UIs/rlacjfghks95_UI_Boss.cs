using UnityEngine;
using UnityEngine.UI;

public class rlacjfghks95_UI_Boss : MonoBehaviour
{
    [SerializeField] private Slider _hpSlider;
    [SerializeField] private rlacjfghks95_BossController _boss;

    private void Awake()
    {
        if (_hpSlider == null)
            _hpSlider = GetComponentInChildren<Slider>(true);
    }

    private void OnEnable()
    {
        BindBoss();
        if (_boss == null)
            return;

        _boss.HpChanged += SetHp;
        SetHp(_boss.CurrentHp, _boss.MaxHp);
    }

    private void OnDisable()
    {
        if (_boss != null)
            _boss.HpChanged -= SetHp;
    }

    private void BindBoss()
    {
        if (_boss != null)
            return;

        _boss = FindFirstObjectByType<rlacjfghks95_BossController>();
    }

    private void SetHp(int currentHp, int maxHp)
    {
        _hpSlider.minValue = 0f;
        _hpSlider.maxValue = maxHp;
        _hpSlider.value = currentHp;
    }
}
