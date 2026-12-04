using System;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    static GameManager _instance = null;
    static public GameManager Instance { get { return _instance; } }

    [SerializeField] Sprite[] partIcons;

    public Sprite[] PartIcons => partIcons;
    public int Soul { get; private set; } = 20;
    public int Gold { get; private set; }
    public int Hourglass { get; private set; }
    public int SlotRank { get; private set; } = 1;
    // 이번 강화에 골드를 넣은 횟수
    public int UpgradeStep { get; private set; }
    public bool IsUpgrading { get; private set; }
    public TimeSpan UpgradeRemain => upgradeEnd - DateTime.UtcNow;
    public readonly Equipment[] Equips = new Equipment[Define.EquipCount];

    public int Level { get; private set; } = 1;
    public double Exp { get; private set; }
    public int Points { get; private set; }
    public int TrainStage { get; private set; }
    public readonly int[] TrainPoints = new int[3];
    public readonly int[] JobRanks = new int[2];

    public Action OnChanged = null;
    // 받은 포인트를 넘긴다.
    public Action<int> OnLevelUp = null;
    public Action OnSlotUpgraded = null;

    DateTime upgradeEnd;

    // 슬롯과 나란히 자라 전체 능력치의 약 20%를 맡도록 맞춘 값이다.
    public double ExpToNext => 40 * Math.Pow(1.9, (Level - 1) / 30.0);
    public bool CanPromote => TrainPoints.All(point => point == Define.TrainMax);
    public bool CanTrain => Points > 0 && !CanPromote;

    public double JobScale => Math.Pow(Define.JobScale, JobRanks.Sum());
    public bool IsTrialReady => CanTrial(Job.Warrior) || CanTrial(Job.Witch);

    public double WarriorAttack => GetStat(Stat.Attack);
    public double WitchAttack => WarriorAttack * Define.WitchAttackRate;
    public double MaxHp => GetStat(Stat.Hp);
    public double Regen => GetStat(Stat.Regen);
    public double Defense => GetStat(Stat.Defense);
    public double CombatPower => Define.GetCombatPower(WarriorAttack, MaxHp, Regen, Defense);

    // 강화 한 번에 세 번 나눠 넣는 골드의 한 번 금액
    public int UpgradeGold
    {
        get
        {
            int step = SlotRank - 1;
            double cost = 2 * (4 + 2 * step + step * step / 4) + step * (step + 1) / 2;
            // Lv.20까지 배율이 올라가고, Lv.10부터는 레벨마다 8%씩 더 비싸진다.
            cost *= Math.Min(20, 6 + step * 0.74) * Math.Pow(1.08, Math.Max(0, SlotRank - 10));
            return (int)Math.Round(cost / Define.UpgradeStepCount) * 10;
        }
    }

    public bool CanUpgrade => UpgradeStep < Define.UpgradeStepCount && Gold >= UpgradeGold;
    public bool CanLevelUpSlot => UpgradeStep == Define.UpgradeStepCount && !IsUpgrading;
    // 보물 슬롯을 돌려 얻는 경험치 배율
    public double ExpScale => Math.Pow(Define.ExpGrowth, SlotRank - 1);

    // Lv.10 1분, Lv.20 12분, Lv.30 1시간, Lv.40 3시간 30분, Lv.50 10시간
    public TimeSpan UpgradeTime => SlotRank < 10 ? TimeSpan.FromSeconds(Define.UpgradeSeconds[SlotRank - 1])
        : TimeSpan.FromMinutes(Math.Ceiling(Math.Pow(SlotRank / 10.0, 3) * Math.Pow(1.04, SlotRank - 10)));

    private void Awake()
    {
        _instance = this;
    }

    private void Update()
    {
        if (IsUpgrading && UpgradeRemain <= TimeSpan.Zero)
        {
            IsUpgrading = false;
            OnChanged?.Invoke();
        }
    }

    public void LevelUpSlot()
    {
        UpgradeStep = 0;
        SlotRank++;
        OnChanged?.Invoke();
        OnSlotUpgraded?.Invoke();
    }

    public double GetStat(Stat _stat)
    {
        return GetEquipStat(_stat) + (_stat == Stat.Defense ? 0 : GetBaseStat(_stat));
    }

    public double GetBaseStat(Stat _stat)
    {
        return GetStageStat(_stat) * (1 + Define.TrainRate * TrainPoints[(int)_stat]);
    }

    public double GetTrainValue(Stat _stat)
    {
        return GetStageStat(_stat) * Define.TrainRate;
    }

    public double GetPromoteValue(Stat _stat)
    {
        return GetStageStat(_stat) * Define.PromoteRate;
    }

    // 현재 수련 단계를 시작할 때의 수치
    double GetStageStat(Stat _stat)
    {
        return JobScale * Define.BaseStats[(int)_stat] * Math.Pow(1 + Define.TrainRate * Define.TrainMax + Define.PromoteRate, TrainStage);
    }

    public double GetEquipStat(Stat _stat)
    {
        return Equips.Sum(item => item?.GetStat(_stat) ?? 0);
    }

    public void AddSoul(int _value)
    {
        Soul += _value;
        OnChanged?.Invoke();
    }

    public void AddGold(int _value)
    {
        Gold += _value;
        OnChanged?.Invoke();
    }

    public void AddHourglass(int _value)
    {
        Hourglass += _value;
        OnChanged?.Invoke();
    }

    public void AddExp(double _value)
    {
        Exp += _value;
        int points = 0;
        while (Exp >= ExpToNext)
        {
            Exp -= ExpToNext;
            Level++;
            points += Define.PointPerLevel;
        }
        Points += points;

        if (points > 0)
            OnLevelUp?.Invoke(points);
        OnChanged?.Invoke();
    }

    public void Train(Stat _stat)
    {
        Points--;
        TrainPoints[(int)_stat]++;
        OnChanged?.Invoke();
    }

    public void Promote()
    {
        TrainStage++;
        Array.Clear(TrainPoints, 0, TrainPoints.Length);
        OnChanged?.Invoke();
    }

    public int GetTrialStage(Job _job)
    {
        return Define.TrialFirstStage + Define.TrialStageGap * ((int)_job + JobRanks.Length * JobRanks[(int)_job]);
    }

    // 시련을 이길 수 있는 전투력
    public double GetTrialPower(Job _job)
    {
        return Define.Power(GetTrialStage(_job)) * Define.TrialPowerScale;
    }

    public bool CanTrial(Job _job)
    {
        return CombatPower >= GetTrialPower(_job);
    }

    public void AdvanceJob(Job _job)
    {
        JobRanks[(int)_job]++;
        OnChanged?.Invoke();
    }

    public bool IsBetter(Equipment _item)
    {
        return _item.Value > (Equips[(int)_item.Part]?.Value ?? 0);
    }

    public void Equip(Equipment _item)
    {
        if (Equips[(int)_item.Part] != null)
            Gold += Define.GetGold(Define.MissGold, SlotRank);

        Equips[(int)_item.Part] = _item;
        OnChanged?.Invoke();
    }

    public void PayUpgrade()
    {
        Gold -= UpgradeGold;
        UpgradeStep++;
        if (UpgradeStep == Define.UpgradeStepCount)
        {
            upgradeEnd = DateTime.UtcNow + UpgradeTime;
            IsUpgrading = UpgradeTime > TimeSpan.Zero;
        }
        OnChanged?.Invoke();
    }

    public void UseHourglass(int _count)
    {
        Hourglass -= _count;
        upgradeEnd -= TimeSpan.FromMinutes(_count * Define.HourglassMinutes);
        OnChanged?.Invoke();
    }

    // 재생 중 Inspector의 GameManager 우클릭 메뉴에서 실행하는 테스트용
    [ContextMenu("테스트/잔향 1000 받기")]
    void TestAddSoul()
    {
        AddSoul(1000);
    }

    [ContextMenu("테스트/골드 10000 받기")]
    void TestAddGold()
    {
        AddGold(10000);
    }

    [ContextMenu("테스트/모래시계 10개 받기")]
    void TestAddHourglass()
    {
        AddHourglass(10);
    }

    [ContextMenu("테스트/강화 바로 끝내기")]
    void TestFinishUpgrade()
    {
        upgradeEnd = DateTime.UtcNow;
    }

    [ContextMenu("테스트/30레벨 올리기")]
    void TestLevelUp()
    {
        for (int i = 0; i < 30; i++)
            AddExp(ExpToNext - Exp);
    }

    [ContextMenu("테스트/전사 전직")]
    void TestWarriorJob()
    {
        AdvanceJob(Job.Warrior);
    }

    [ContextMenu("테스트/마녀 전직")]
    void TestWitchJob()
    {
        AdvanceJob(Job.Witch);
    }

    [ContextMenu("테스트/신화 장비 받기")]
    void TestMyth()
    {
        UISlot slot = FindObjectOfType<UISlot>();
        slot.StartCoroutine(slot.CoTestEquip(new Equipment((EquipPart)UnityEngine.Random.Range(0, Define.EquipCount), Rarity.Myth, SlotRank)));
    }

    [ContextMenu("테스트/다음 돌리기에 6줄")]
    void TestSixLines()
    {
        EquipPart[] board = new EquipPart[9];
        board[1] = EquipPart.Hat;
        FindObjectOfType<UISlot>().SetTestBoard(board);
    }

    [ContextMenu("테스트/다음 돌리기에 8줄")]
    void TestEightLines()
    {
        FindObjectOfType<UISlot>().SetTestBoard(new EquipPart[9]);
    }
}
