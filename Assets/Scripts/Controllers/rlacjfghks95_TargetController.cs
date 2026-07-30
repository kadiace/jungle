using UnityEngine;

public class rlacjfghks95_TargetController : MonoBehaviour
{
    [SerializeField] private rlacjfghks95_BossController boss;

    public rlacjfghks95_BossController Boss => boss;

    public void SetBoss(rlacjfghks95_BossController targetBoss)
    {
        boss = targetBoss;
    }
}
