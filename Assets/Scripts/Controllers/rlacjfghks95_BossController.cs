using UnityEngine;

public class rlacjfghks95_BossController : rlacjfghks95_Combatant
{
    private const int BossMaxHp = 30;

    private void Awake()
    {
        SetHp(BossMaxHp, BossMaxHp);
    }
}
