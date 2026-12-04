using System;
using System.Collections;
using UnityEngine;

public class Warrior : CharacterBase
{
    [SerializeField] float attackRange;
    [SerializeField] FadeEffect slashPrefab;
    [SerializeField] GameObject spinPrefab;
    [SerializeField] float stepDistance;
    [SerializeField] float stepTime;
    [SerializeField] float dashDistance;
    [SerializeField] float dashTime;
    [SerializeField] float dashCooldown;
    [SerializeField] FadeEffect afterImagePrefab;
    // 이 거리 안에서 가장 앞에 있는 적의 높이로 움직인다.
    [SerializeField] float sightRange;
    [SerializeField] float sideTime;
    [SerializeField] float minY;
    [SerializeField] float maxY;

    public float HomeX { get; private set; }
    public bool IsFighting => isDashing || IsAttacking || BattleController.Instance.FindTarget(transform.position.x + attackRange) != null;

    float dashTimer;
    float goalX;
    float moveSpeed;
    bool isDashing;
    float slashAngle = 25;
    float spin;
    float sideSpeed;

    private void Awake()
    {
        HomeX = transform.position.x;
    }

    protected override void Update()
    {
        if (IsDead)
            return;

        MaxHp = GameManager.Instance.MaxHp;
        Hp = Math.Min(MaxHp, Hp + GameManager.Instance.Regen * Time.deltaTime);
        UpdateHpBar();

        run = BattleController.Instance.AdvanceRatio;
        dashTimer -= Time.deltaTime;
        if (moveSpeed > 0)
            Move();
        MoveSide();
        if (!isDashing)
        {
            if (!IsFighting)
                TryDash();
            else if (run == 0 && TryAttack())
                Slash();
        }

        base.Update();

        spin = Mathf.MoveTowards(spin, 0, Time.deltaTime * 5);
        visual.localScale = new Vector3(Mathf.Cos(spin * 2 * Mathf.PI), visual.localScale.y, 1);
    }

    void TryDash()
    {
        // 칼이 닿는 적은 없고 조금만 파고들면 닿을 때
        float x = transform.position.x;
        Monster target = BattleController.Instance.FindTarget(x + attackRange + dashDistance);
        if (target == null || dashTimer > 0)
            return;

        dashTimer = dashCooldown;
        goalX = x + Mathf.Min(dashDistance, target.transform.position.x - x - 1.4f);
        moveSpeed = dashDistance / dashTime;
        isDashing = true;
        CameraShake.Instance.Shake(0.06f);
    }

    void Move()
    {
        Vector3 position = transform.position;
        float x = Mathf.MoveTowards(position.x, goalX, moveSpeed * Time.deltaTime);
        if (isDashing && Mathf.FloorToInt(x / 0.7f) != Mathf.FloorToInt(position.x / 0.7f))
            Instantiate(afterImagePrefab, position, Quaternion.identity);
        position.x = x;
        transform.position = position;
        if (position.x < goalX)
            return;

        moveSpeed = 0;
        if (isDashing)
            attackTimer = 0;
        isDashing = false;
    }

    void MoveSide()
    {
        // 적도 전사를 에워싸러 오므로 싸우는 동안에는 높이를 바꾸지 않는다.
        Vector3 position = transform.position;
        Monster target = IsFighting && !isDashing ? null : BattleController.Instance.FindTarget(position.x + sightRange);
        float goalY = target == null ? position.y : Mathf.Clamp(target.transform.position.y, minY, maxY);
        position.y = Mathf.SmoothDamp(position.y, goalY, ref sideSpeed, sideTime);
        transform.position = position;
    }

    void Slash()
    {
        Monster target = BattleController.Instance.FindTarget(transform.position.x + attackRange);
        if (TrySkill())
            StartCoroutine(CoSpin());
        else
        {
            slashAngle = -slashAngle;
            Instantiate(slashPrefab, target.transform.position + new Vector3(-0.4f, 0.55f), Quaternion.Euler(0, 0, slashAngle - 75));
            target.TakeDamage(GameManager.Instance.WarriorAttack, new Color(1, 0.95f, 0.8f));
        }

        if (!target.IsDead)
            return;

        // 쓰러뜨려 앞이 빈 만큼만 내딛는다.
        float x = transform.position.x;
        Monster next = BattleController.Instance.FindTarget(x + attackRange);
        float space = next == null ? stepDistance : next.transform.position.x - x - 1.2f;
        if (space <= 0)
            return;

        goalX = x + Mathf.Min(stepDistance, space);
        moveSpeed = stepDistance / stepTime;
    }

    IEnumerator CoSpin()
    {
        // 1차 전직부터 두 번 돈다.
        int count = GameManager.Instance.JobRanks[(int)Job.Warrior] > 0 ? 2 : 1;
        for (int i = 0; i < count && !IsDead; i++)
        {
            spin = 1;
            Destroy(Instantiate(spinPrefab, transform), 0.5f);
            CameraShake.Instance.Shake(0.06f);
            foreach (Monster monster in BattleController.Instance.FindTargets(transform.position.x + attackRange, Define.SpinTargetCount))
                monster.TakeDamage(GameManager.Instance.WarriorAttack, new Color(1, 0.8f, 0.3f));
            yield return new WaitForSeconds(0.22f);
        }
    }

    // 앞서 나간 만큼 베지 않는 동안 화면이 따라가며, 그 속도를 돌려준다.
    public float FollowCamera()
    {
        float lead = transform.position.x - HomeX;
        if (moveSpeed > 0 || IsAttacking || lead <= 0)
            return 0;

        float move = Mathf.Min(lead, (1 + lead * 3) * Time.deltaTime);
        transform.position += Vector3.left * move;
        return move / Time.deltaTime;
    }

    public void Revive()
    {
        MaxHp = Hp = GameManager.Instance.MaxHp;
        visual.localRotation = Quaternion.identity;
        UpdateHpBar();
    }

    public override void TakeDamage(double _damage, Color _color)
    {
        // 방어력이 공격과 같으면 절반만 맞는다. 공격이 클수록 덜 막는다.
        base.TakeDamage(_damage * _damage / (_damage + GameManager.Instance.Defense), _color);
        if (!IsDead)
            return;

        UpdateHpBar();
        isDashing = false;
        moveSpeed = 0;
        visual.localRotation = Quaternion.Euler(0, 0, 90);
    }

    // 개발 중 범위 확인용
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Vector3 end = transform.position + Vector3.right * attackRange;
        Gizmos.DrawLine(end + Vector3.down, end + Vector3.up * 2);
    }
}
