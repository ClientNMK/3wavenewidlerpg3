using UnityEngine;
using UnityEngine.Rendering;

public class CharacterBase : MonoBehaviour
{
    [SerializeField] protected Transform visual;
    [SerializeField] Transform hpBar;
    [SerializeField] Transform hpTrail;
    [SerializeField] protected float attackInterval;
    [SerializeField] Vector2 attackMotion;

    public double Hp { get; protected set; }
    public double MaxHp { get; protected set; }
    public bool IsDead => Hp <= 0;
    public float HpRatio => (float)(Hp / MaxHp);
    // 방금 깎인 체력을 흰색으로 남겨 보여주는 위치
    public float TrailRatio { get; private set; } = 1;
    public float AttackInterval => attackInterval;
    public bool IsAttacking => motion > 0;
    public int SkillCount { get; private set; }

    protected float run;
    protected float attackTimer;
    float motion;
    float trailDelay;
    float runPhase;
    SortingGroup sortingGroup;

    private void Start()
    {
        sortingGroup = GetComponent<SortingGroup>();
    }

    protected virtual void Update()
    {
        sortingGroup.sortingOrder = -Mathf.RoundToInt(transform.position.y * 100);
        motion = Mathf.MoveTowards(motion, 0, Time.deltaTime * 5);
        Vector2 position = attackMotion * motion;
        runPhase += (8 + 8 * run) * Time.deltaTime;
        position.y += Mathf.Abs(Mathf.Sin(runPhase)) * 0.16f * run;
        visual.localPosition = position;
        visual.localRotation = Quaternion.Euler(0, 0, -(8 * motion + (12 + 4 * Mathf.Sin(runPhase * 2)) * run) * Mathf.Sign(attackMotion.x));
        visual.localScale = new Vector3(1, 1 + Mathf.Sin(Time.time * 4) * 0.015f, 1);
    }

    protected bool TryAttack()
    {
        attackTimer -= Time.deltaTime;
        if (attackTimer > 0)
            return false;

        attackTimer = attackInterval;
        motion = 1;
        return true;
    }

    protected bool TrySkill()
    {
        SkillCount = (SkillCount + 1) % Define.SkillInterval;
        return SkillCount == 0;
    }

    protected void UpdateHpBar()
    {
        trailDelay -= Time.deltaTime;
        if (TrailRatio <= HpRatio)
            TrailRatio = HpRatio;
        else if (trailDelay <= 0)
            TrailRatio = Mathf.MoveTowards(TrailRatio, HpRatio, (0.2f + (TrailRatio - HpRatio) * 5) * Time.deltaTime);

        hpBar.localScale = new Vector3(HpRatio, 1, 1);
        hpTrail.localScale = new Vector3(TrailRatio, 1, 1);
    }

    public virtual void TakeDamage(double _damage, Color _color)
    {
        // 이미 줄어드는 중이면 연속으로 맞아도 다시 기다리지 않는다.
        if (TrailRatio <= HpRatio)
            trailDelay = 0.12f;
        Hp = System.Math.Max(0, Hp - _damage);
        BattleController.Instance.ShowDamage(transform.position, _damage, _color);
    }
}
