using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BattleController : MonoBehaviour
{
    static BattleController _instance = null;
    static public BattleController Instance { get { return _instance; } }

    [SerializeField] Warrior warrior;
    [SerializeField] Witch witch;
    [SerializeField] Monster monsterPrefab;
    [SerializeField] Monster bossPrefab;
    [SerializeField] Monster trialPrefab;
    [SerializeField] DamageText damageTextPrefab;
    [SerializeField] FadeEffect levelUpPrefab;
    [SerializeField] float runSpeed;
    [SerializeField] float spawnDistance;
    [SerializeField] int maxMonsterCount;

    // 적이 걸어 다니는 바닥의 아래쪽 끝과 위쪽 끝
    public const float FloorBottom = -2.25f;
    public const float FloorTop = -0.9f;

    // 전사 앞을 반원으로 에워싸는 자리. 이 자리에 선 고블린만 공격한다.
    static readonly Vector2[] slots = { new(1.15f, 0.6f), new(1.55f, 0.22f), new(1.6f, -0.2f), new(1.25f, -0.58f) };
    readonly Monster[] slotOwners = new Monster[slots.Length];

    public readonly List<Monster> Monsters = new();
    public Warrior Warrior => warrior;
    public int Stage { get; private set; } = 1;
    public int MaxStage { get; private set; } = 1;
    public int Wave { get; private set; }
    public bool IsBossWave => Wave == Define.WaveCount;
    public bool IsBossFailed { get; private set; }

    // 전직 시련 중인 캐릭터. 시련이 아니면 null
    public Job? TrialJob { get; private set; }
    public bool IsBossFight => IsBossWave || TrialJob != null;

    public Monster Boss { get; private set; }
    public string BossName { get; private set; }
    public float BossTimeLimit { get; private set; }
    public float BossTime { get; private set; }

    public float ScrollSpeed { get; private set; }
    public float ScrollRatio => Mathf.Clamp01(ScrollSpeed / runSpeed);
    public float AdvanceRatio => advanceSpeed / runSpeed;

    float advanceSpeed;
    int killCount;
    bool isBossRequested;
    Job? requestedTrial;
    bool isTimeOver;
    int huntStage = 1;
    bool IsInterrupted => warrior.IsDead || isBossRequested || requestedTrial != null;

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        warrior.Revive();
        GameManager.Instance.OnLevelUp += HandleLevelUp;
        StartCoroutine(CoBattle());
    }

    private void Update()
    {
        // 칼이 닿는 적이 있으면 서서 베고, 없으면 달린다.
        bool isStopped = warrior.IsDead || warrior.IsFighting;
        advanceSpeed = Mathf.MoveTowards(advanceSpeed, isStopped ? 0 : runSpeed, (isStopped ? 40 : 15) * Time.deltaTime);
        ScrollSpeed = advanceSpeed + warrior.FollowCamera();
    }

    IEnumerator CoBattle()
    {
        while (true)
        {
            if (requestedTrial != null)
            {
                yield return CoTrial();
                continue;
            }

            if (isBossRequested)
            {
                isBossRequested = false;
                IsBossFailed = false;
                huntStage = Stage;
                Stage = MaxStage;
                Wave = Define.WaveCount;
                ClearMonsters();
                warrior.Revive();
            }

            GameManager.Instance.OnChanged?.Invoke();
            yield return IsBossWave ? CoBossWave(bossPrefab, Stage, "고블린 대장", Define.BossTimeLimit) : CoNormalWave();

            if (isBossRequested || requestedTrial != null)
                continue;

            if (warrior.IsDead || isTimeOver)
            {
                isTimeOver = false;
                yield return new WaitForSeconds(1.5f);
                // 일반 구간에서 쓰러지면 한 스테이지 아래에서, 고블린 대장에게 지면 도전 전 스테이지에서 사냥한다.
                if (IsBossWave)
                    Stage = huntStage;
                else if (Stage > 1)
                {
                    Stage--;
                    UIEffect.Instance.ShowBanner($"{Stage}층에서 힘을 기릅니다", new Color(0.6f, 0.8f, 1));
                }
                IsBossFailed |= IsBossWave || Stage < MaxStage;
                Wave = 0;
                ClearMonsters();
                warrior.Revive();
            }
            else if (IsBossWave)
            {
                bool isHourglass = Stage % Define.HourglassStage == 0;
                UIEffect.Instance.ShowBanner($"세계의 탑 {Stage}층 돌파{(isHourglass ? " · 모래시계 +1" : "")}", new Color(1, 0.8f, 0.3f));
                if (isHourglass)
                    GameManager.Instance.AddHourglass(1);
                Stage++;
                MaxStage = huntStage = Stage;
                Wave = 0;
                warrior.Revive();
            }
            else
            {
                Wave++;
                // 고블린 대장에게 진 뒤에는 재도전을 누를 때까지 일반 구간을 반복한다.
                if (IsBossWave && IsBossFailed)
                    Wave = 0;
            }
        }
    }

    IEnumerator CoNormalWave()
    {
        int clump = 0;
        for (int i = 0; i < Define.MonsterPerWave && !IsInterrupted; i++)
        {
            Spawn(monsterPrefab, Stage, Random.Range(-2.2f, -0.95f));
            // 2~5마리씩 뭉쳐 나오고 사이가 잠깐 빈다.
            if (clump == 0)
                clump = Random.Range(2, 6);
            clump--;
            yield return new WaitForSeconds(clump > 0 ? Random.Range(0.05f, 0.12f) : Random.Range(0.5f, 1.4f));
            yield return new WaitUntil(() => Monsters.Count < maxMonsterCount || IsInterrupted);
        }

        if (Wave == Define.WaveCount - 1 && !IsBossFailed)
            yield return new WaitUntil(() => Monsters.Count == 0 || IsInterrupted);
    }

    // 이기든 지든 시련 전의 층과 구간으로 돌아가 사냥을 잇는다.
    IEnumerator CoTrial()
    {
        Job job = requestedTrial.Value;
        TrialJob = job;
        requestedTrial = null;
        ClearMonsters();
        warrior.Revive();
        GameManager.Instance.OnChanged?.Invoke();
        yield return CoBossWave(trialPrefab, GameManager.Instance.GetTrialStage(job), $"{Define.JobNames[(int)job]}의 시련", Define.TrialTimeLimit);

        if (!warrior.IsDead && !isTimeOver)
        {
            yield return new WaitForSeconds(0.6f);
            Transform character = job == Job.Warrior ? warrior.transform : witch.transform;
            Instantiate(levelUpPrefab, character.position + Vector3.up * 1.5f, Quaternion.identity, character);
            double power = GameManager.Instance.CombatPower;
            GameManager.Instance.AdvanceJob(job);
            UIEffect.Instance.ShowJob($"<size=56>{Define.JobNames[(int)job]} {GameManager.Instance.JobRanks[(int)job]}차 전직!</size>  <size=32>전투력 {Define.FormatPower(power)} → {Define.FormatPower(GameManager.Instance.CombatPower)}</size>",
                Camera.main.WorldToScreenPoint(character.position + Vector3.up));
            yield return new WaitForSeconds(2);
        }
        else
            yield return new WaitForSeconds(1.5f);

        isTimeOver = false;
        TrialJob = null;
        ClearMonsters();
        warrior.Revive();
    }

    IEnumerator CoBossWave(Monster _prefab, int _stage, string _name, float _timeLimit)
    {
        BossName = _name;
        BossTime = BossTimeLimit = _timeLimit;
        Boss = Spawn(_prefab, _stage, -1.4f);
        UIEffect.Instance.ShowBanner(_name + (TrialJob == null ? " 등장" : ""), new Color(1, 0.3f, 0.3f));

        // 처음 맞은 순간부터 시간이 줄어든다.
        yield return new WaitUntil(() => Boss.Hp < Boss.MaxHp || IsInterrupted);
        while (Monsters.Count > 0 && !IsInterrupted && BossTime > 0)
        {
            BossTime -= Time.deltaTime;
            yield return null;
        }

        isTimeOver = Monsters.Count > 0 && !IsInterrupted;
        if (isTimeOver)
        {
            ClearMonsters();
            UIEffect.Instance.ShowBanner("시간 초과", new Color(1, 0.45f, 0.4f));
        }
    }

    Monster Spawn(Monster _prefab, int _stage, float _y)
    {
        Monster monster = Instantiate(_prefab, new Vector3(warrior.HomeX + spawnDistance, _y), Quaternion.identity, transform);
        monster.Setup(_stage);
        Monsters.Add(monster);
        return monster;
    }

    void ClearMonsters()
    {
        foreach (Monster monster in Monsters)
            Destroy(monster.gameObject);
        Monsters.Clear();
    }

    public Monster FindTarget(float _maxX)
    {
        Monster target = null;
        foreach (Monster monster in Monsters)
        {
            float x = monster.transform.position.x;
            if (x <= _maxX && (target == null || x < target.transform.position.x))
                target = monster;
        }
        return target;
    }

    // 앞에 있는 적부터 고른다.
    public Monster[] FindTargets(float _maxX, int _count)
    {
        return Monsters.Where(monster => monster.transform.position.x <= _maxX).OrderBy(monster => monster.transform.position.x).Take(_count).ToArray();
    }

    // 가장 가까운 빈자리를 차지한다. 없으면 -1
    public int TakeSlot(Monster _monster)
    {
        int nearest = -1;
        for (int i = 0; i < slots.Length; i++)
        {
            bool isEmpty = slotOwners[i] == null || slotOwners[i].IsDead;
            if (isEmpty && (nearest < 0 || SlotDistance(i, _monster) < SlotDistance(nearest, _monster)))
                nearest = i;
        }

        if (nearest >= 0)
            slotOwners[nearest] = _monster;
        return nearest;
    }

    float SlotDistance(int _slot, Monster _monster)
    {
        return Vector2.Distance(GetSlotPosition(_slot), _monster.transform.position);
    }

    public Vector2 GetSlotPosition(int _slot)
    {
        Vector2 position = (Vector2)warrior.transform.position + slots[_slot];
        // 바닥 밖이면 고블린이 닿지 못해 공격하지 않는다.
        position.y = Mathf.Clamp(position.y, FloorBottom, FloorTop);
        return position;
    }

    public void OnMonsterDead(Monster _monster)
    {
        Monsters.Remove(_monster);
        if (TrialJob != null)
            return;

        Vector3 position = Camera.main.WorldToScreenPoint(_monster.transform.position + Vector3.up * 0.6f);
        position.z = 0;
        GameManager.Instance.AddGold(_monster.Gold);
        UIInGame.Instance.ShowGold(position, _monster.Gold);
        if (++killCount % _monster.KillPerSoul != 0)
            return;

        UIInGame.Instance.ShowSoul(position, _monster.Soul);
        GameManager.Instance.AddSoul(_monster.Soul);
    }

    void HandleLevelUp(int _points)
    {
        if (warrior.IsDead)
            return;

        warrior.Revive();
        Instantiate(levelUpPrefab, warrior.transform.position + Vector3.up * 1.5f, Quaternion.identity, warrior.transform);
        UIEffect.Instance.ShowBanner($"레벨 업! Lv.{GameManager.Instance.Level}  ·  포인트 +{_points}", new Color(1, 0.85f, 0.4f));
    }

    public void RequestBoss()
    {
        isBossRequested = true;
    }

    public void RequestTrial(Job _job)
    {
        requestedTrial = _job;
    }

    public void ShowDamage(Vector3 _position, double _damage, Color _color)
    {
        Vector3 offset = new Vector3(Random.Range(-0.2f, 0.2f), 1.3f);
        Instantiate(damageTextPrefab, _position + offset, Quaternion.identity).Setup(_damage, _color);
    }
}
