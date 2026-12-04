using System.Collections;
using UnityEngine;

public class Monster : CharacterBase
{
    [SerializeField] double hpScale;
    [SerializeField] double damageScale;
    [SerializeField] int soul;
    [SerializeField] int killPerSoul;
    [SerializeField] int gold;
    [SerializeField] float moveSpeed;
    [SerializeField] float bossGap;
    [SerializeField] GameObject hpGroup;
    [SerializeField] FadeEffect hitPrefab;
    [SerializeField] ParticleSystem deathPrefab;
    [SerializeField] float deathShake;

    public int Soul => soul;
    public int KillPerSoul => killPerSoul;
    public int Gold { get; private set; }

    double damage;
    float speed;
    float waitGap;
    int slot = -1;
    float hit;

    public void Setup(int _stage)
    {
        MaxHp = Hp = Define.Power(_stage) * hpScale;
        damage = Define.Power(_stage) * damageScale;
        Gold = Define.GetGold(gold, _stage);
        speed = moveSpeed * Random.Range(0.75f, 1.35f);
        waitGap = Random.Range(2.2f, 3.6f);
        attackTimer = attackInterval;
    }

    protected override void Update()
    {
        if (IsDead)
            return;

        Warrior warrior = BattleController.Instance.Warrior;
        Vector2 warriorPosition = warrior.transform.position;
        Vector2 position = transform.position;
        position.x -= BattleController.Instance.ScrollSpeed * Time.deltaTime;

        if (bossGap == 0 && slot < 0 && position.x < warriorPosition.x + 3)
            slot = BattleController.Instance.TakeSlot(this);

        // 자리가 없으면 뒤에서 서로 밀치며 빈자리를 기다린다.
        Vector2 goal = new Vector2(warriorPosition.x + waitGap, position.y);
        if (bossGap > 0)
            goal = warriorPosition + new Vector2(bossGap, 0.2f);
        else if (slot >= 0)
            goal = BattleController.Instance.GetSlotPosition(slot);
        else
            position += GetPush(position) * 4 * Time.deltaTime;

        // 전사가 다가와도 뒤로 물러나지 않는다.
        goal.x = Mathf.Min(goal.x, position.x);

        Vector2 moved = Vector2.MoveTowards(position, goal, speed * Time.deltaTime);
        moved.x = Mathf.Max(moved.x, warriorPosition.x + 1.1f);
        moved.y = Mathf.Clamp(moved.y, BattleController.FloorBottom, BattleController.FloorTop);
        transform.position = moved;

        bool isArrived = Vector2.Distance(moved, goal) < 0.15f;
        run = isArrived ? 0 : 0.5f;
        if (isArrived && (bossGap > 0 || slot >= 0) && !warrior.IsDead && TryAttack())
            warrior.TakeDamage(damage, new Color(1, 0.35f, 0.3f));

        base.Update();
        UpdateHpBar();

        hit = Mathf.MoveTowards(hit, 0, Time.deltaTime * 6);
        visual.localPosition += Vector3.right * hit * 0.15f;
        visual.localScale = new Vector3(1 + hit * 0.25f, 1 - hit * 0.2f, 1);
    }

    Vector2 GetPush(Vector2 _position)
    {
        Vector2 push = Vector2.zero;
        foreach (Monster monster in BattleController.Instance.Monsters)
        {
            // 바닥은 비스듬히 보이므로 위아래 거리를 더 멀게 친다.
            Vector2 away = _position - (Vector2)monster.transform.position;
            away.y *= 1.6f;
            if (monster != this && away.magnitude < 0.75f)
                push += away.normalized * (0.75f - away.magnitude);
        }

        // 앞쪽이 막혔을 때 뒤로 밀리지 않고 옆으로만 비켜선다.
        push.x = 0;
        return push;
    }

    public override void TakeDamage(double _damage, Color _color)
    {
        base.TakeDamage(_damage, _color);
        hit = 1;
        // 일반 고블린은 맞아서 살아 있는 동안만 체력바를 보인다. 고블린 대장은 상단의 큰 체력바를 쓴다.
        hpGroup.SetActive(bossGap == 0 && !IsDead);
        Vector3 center = transform.position + Vector3.up * 0.6f;
        Instantiate(hitPrefab, center, Quaternion.Euler(0, 0, Random.Range(0f, 90f)));
        if (!IsDead)
            return;

        Instantiate(deathPrefab, center, Quaternion.identity);
        CameraShake.Instance.Shake(deathShake);
        BattleController.Instance.OnMonsterDead(this);
        StartCoroutine(CoDie());
    }

    IEnumerator CoDie()
    {
        for (float time = 0; time < 0.25f; time += Time.deltaTime)
        {
            visual.localScale = Vector3.one * (1 - time / 0.25f);
            transform.position += Vector3.left * BattleController.Instance.ScrollSpeed * Time.deltaTime;
            yield return null;
        }
        Destroy(gameObject);
    }
}
