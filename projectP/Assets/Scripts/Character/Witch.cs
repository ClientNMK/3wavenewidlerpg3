using UnityEngine;

public class Witch : CharacterBase
{
    [SerializeField] float attackRange;
    [SerializeField] MagicProjectile projectilePrefab;
    [SerializeField] Fireball fireballPrefab;
    [SerializeField] float followTime;
    // 전사보다 위쪽에 서는 간격
    [SerializeField] float followGap;

    float sideSpeed;

    protected override void Update()
    {
        Vector3 position = transform.position;
        position.y = Mathf.SmoothDamp(position.y, BattleController.Instance.Warrior.transform.position.y + followGap, ref sideSpeed, followTime);
        transform.position = position;
        run = Mathf.Max(BattleController.Instance.ScrollRatio, Mathf.Min(1, Mathf.Abs(sideSpeed)));
        Monster target = BattleController.Instance.FindTarget(transform.position.x + attackRange);
        if (target != null && !BattleController.Instance.Warrior.IsDead && TryAttack())
        {
            if (TrySkill())
                ShootFireball();
            else
                Instantiate(projectilePrefab, transform.position + new Vector3(0.6f, 1.25f), Quaternion.identity).Setup(target);
        }

        base.Update();
    }

    void ShootFireball()
    {
        // 1차 전직부터 두 발을 서로 다른 적에게 쏜다. 적이 하나면 모두 그 적에게 간다.
        int count = GameManager.Instance.JobRanks[(int)Job.Witch] > 0 ? 2 : 1;
        Monster[] targets = BattleController.Instance.FindTargets(transform.position.x + attackRange, count);
        for (int i = 0; i < count; i++)
            Instantiate(fireballPrefab, transform.position + new Vector3(0.6f - 0.9f * i, 1.25f + 0.5f * i), Quaternion.identity).Setup(targets[i % targets.Length]);
    }

    // 개발 중 범위 확인용
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.8f, 0.5f, 1);
        Vector3 end = transform.position + Vector3.right * attackRange;
        Gizmos.DrawLine(end + Vector3.down, end + Vector3.up * 2);
    }
}
