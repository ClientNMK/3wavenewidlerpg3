using System;
using UnityEngine;

// 앞의 8개는 장비, 뒤의 2개는 슬롯에만 나오는 주머니다.
public enum EquipPart { Sword, Helmet, Armor, Boots, Broom, Hat, Cape, Ring, SoulPouch, GoldPouch }
public enum Rarity { Common, Uncommon, Rare, Epic, Legend, Myth }
// 방어력은 장비로만 오르고 수련에는 없다.
public enum Stat { Attack, Hp, Regen, Defense }
public enum Job { Warrior, Witch }

// EquipPart, Rarity, Stat, Job 순서와 배열 순서가 일치해야 한다.
public static class Define
{
    public const int EquipCount = 8;
    public const int WaveCount = 4;
    public const int MonsterPerWave = 25;
    public const float BossTimeLimit = 30;
    public const float TrialTimeLimit = 60;
    // 전직 시련은 15층 수준에서 시작해 전사와 마녀가 번갈아 20층씩 높아진다.
    public const int TrialFirstStage = 15;
    public const int TrialStageGap = 20;
    // 시련 층의 기준값에 곱해 권장 전투력을 구한다.
    public const double TrialPowerScale = 6;
    // 전직할 때마다 전사와 마녀의 모든 능력치에 곱해진다.
    public const double JobScale = 3;
    public const int HourglassMinutes = 10;
    // 모래시계를 주는 스테이지 간격
    public const int HourglassStage = 5;
    public const int UpgradeStepCount = 3;
    // 꽝이 나오거나 장비를 갈아 끼울 때 받는 골드
    public const int MissGold = 20;
    // 스테이지나 보물 슬롯 1레벨마다 기본 골드의 5%씩 더 얻는다.
    public const double GoldGrowth = 0.05;
    public const double MissExp = 2;
    // Lv.1~9의 강화 시간(초)
    public static readonly int[] UpgradeSeconds = { 0, 2, 3, 5, 8, 12, 20, 30, 45 };
    // 보물 슬롯 레벨마다 얻는 경험치가 늘어나는 배율
    public const double ExpGrowth = 1.05;
    // 마녀는 공격력의 절반으로 공격한다.
    public const double WitchAttackRate = 0.5;

    // 다섯 번째 공격마다 스킬을 쓴다.
    public const int SkillInterval = 5;
    public const int SpinTargetCount = 4;
    public const double FireballRate = 1.5;
    public static readonly string[] JobNames = { "전사", "마녀" };
    // 전직 전, 1차 전직부터
    public static readonly string[][] SkillTexts =
    {
        new[] { "적 4명까지 공격력 100%", "적 4명까지 공격력 100%\n두 번 회전" },
        new[] { "주변 적 모두 공격력 150%", "주변 적 모두 공격력 150%\n두 발 발사" }
    };

    // 레벨마다 10포인트를 받아 세 능력치를 100포인트씩 채우면 승급한다. 100포인트에 시작 수치의 20%, 승급에 50%가 오른다.
    public const int PointPerLevel = 10;
    public const int TrainMax = 100;
    // 수련 창의 칸 하나를 채우는 포인트
    public const int PipPoint = 10;
    public const double TrainRate = 0.2 / TrainMax;
    public const double PromoteRate = 0.5;

    // 슬롯 칸에서 문양을 구분하는 색
    public static readonly Color[] PartColors =
    {
        new Color32(140, 190, 255, 255), new Color32(222, 226, 236, 255), new Color32(255, 150, 140, 255), new Color32(236, 180, 116, 255),
        new Color32(255, 226, 110, 255), new Color32(190, 145, 255, 255), new Color32(255, 160, 222, 255), new Color32(120, 232, 196, 255),
        new Color32(90, 214, 255, 255), new Color32(255, 196, 64, 255)
    };
    public static readonly string[] PartNames = { "검", "투구", "갑옷", "장화", "빗자루", "모자", "망토", "반지", "잔향 주머니", "금화 주머니" };
    public static readonly string[] PartDescriptions =
    {
        "탑을 오르는 동안 한 번도 부러지지 않은 검.",
        "고블린 도끼쯤은 가볍게 튕겨 낸다.",
        "붉은 망토와 함께 전해 내려온 갑옷.",
        "천 개의 계단을 올라도 지치지 않는 장화.",
        "청소보다 마법이 특기인 빗자루.",
        "주문을 외울 때마다 끝이 살짝 구부러진다.",
        "밤하늘을 잘라 만들었다는 망토.",
        "탑 꼭대기의 빛이 담겨 있다는 반지."
    };

    // 모든 부위가 네 능력치를 올리고, 주력 능력치만 2배로 올린다.
    public static readonly Stat[] PartMainStats = { Stat.Attack, Stat.Defense, Stat.Defense, Stat.Hp, Stat.Attack, Stat.Regen, Stat.Regen, Stat.Hp };
    public static readonly string[] StatNames = { "공격력", "체력", "회복", "방어력" };
    public static readonly double[] BaseStats = { 16, 100, 1 };
    public static readonly double[] StatScales = { 0.242, 0.7, 0.05, 0.025 };

    // 품질이 가장 좋으면 능력치가 20% 높다.
    public const double QualityRate = 0.2;
    public static readonly string[] RarityNames = { "일반", "고급", "희귀", "영웅", "전설", "신화" };
    public static readonly double[] RarityScales = { 1, 1.5, 2.5, 4.5, 9, 18 };
    public static readonly double[] RarityExps = { 4, 6, 10, 20, 50, 100 };
    public static readonly string[] RarityConditions = { "가운데 줄에 2개", "1줄 완성", "2줄 완성", "3줄 완성", "4줄 완성", "5줄 <size=26>(6줄 2개 · 8줄 3개)</size>" };
    // 한 번 돌려 그 희귀도를 하나 이상 얻을 확률(%). 문양 수나 당첨 규칙을 바꾸면 다시 계산한다.
    public static readonly double[] RarityOdds = { 21.6, 6.046, 0.143, 0.0105, 0.0008, 0.0002 };

    // 주머니는 희귀도 순서(2개, 1줄~5줄 이상)대로 보상이 커진다. 잔향은 쓴 것보다 많이 돌려받지 않도록 레벨이 올라도 늘리지 않는다.
    public static readonly int[] PouchSouls = { 2, 30, 90, 300, 900, 3000 };
    public static readonly int[] PouchGolds = { 50, 500, 1500, 5000, 15000, 50000 };
    // 한 종류의 주머니가 나올 확률(%)
    public static readonly double[] PouchOdds = { 2.7, 0.76, 0.0178, 0.0013, 0.0001, 0.00002 };
    public static readonly Color[] RarityColors =
    {
        new Color32(150, 156, 170, 255), new Color32(82, 190, 96, 255), new Color32(74, 144, 226, 255),
        new Color32(164, 92, 222, 255), new Color32(240, 180, 50, 255), new Color32(226, 62, 62, 255)
    };

    static readonly string[] units = { "", "만", "억", "조", "경", "해", "자", "양", "구", "간", "정", "재", "극" };

    // 한 단계에 15%씩 강해지는 공통 성장 곡선. 고블린은 스테이지, 장비는 보물 슬롯 레벨을 넣는다.
    public static double Power(int _level)
    {
        return 5 * Math.Pow(1.15, _level - 1);
    }

    public static int GetGold(int _gold, int _level)
    {
        return (int)Math.Round(_gold * (1 + GoldGrowth * (_level - 1)));
    }

    public static double GetCombatPower(double _attack, double _hp, double _regen, double _defense)
    {
        return _attack * (1 + WitchAttackRate) + _hp / 10 + _regen + _defense * 2;
    }

    // 전투력은 소수점을 버리고 표시한다.
    public static string FormatPower(double _power)
    {
        return Format(Math.Floor(_power));
    }

    public static string FormatTime(TimeSpan _time)
    {
        return _time.TotalHours >= 1 ? $"{(int)_time.TotalHours}:{_time:mm\\:ss}" : $"{_time:mm\\:ss}";
    }

    public static string Format(double _value)
    {
        if (_value < 10000)
            return _value.ToString(_value < 100 ? "0.#" : "N0");

        int unit = 0;
        while (_value >= 10000)
        {
            _value /= 10000;
            unit++;
        }
        return _value.ToString("0.##") + units[unit];
    }
}
