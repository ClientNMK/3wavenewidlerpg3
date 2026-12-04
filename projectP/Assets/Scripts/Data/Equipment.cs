using System;
using System.Linq;

public class Equipment
{
    public readonly EquipPart Part;
    public readonly Rarity Rarity;
    public readonly int Rank;
    // 같은 희귀도와 레벨에서 얼마나 잘 나왔는지 (0~1)
    public readonly double Quality;
    // 네 능력치에 함께 곱해지는 값. 같은 부위끼리는 이 값이 크면 모든 능력치가 높다.
    public readonly double Value;

    public Equipment(EquipPart _part, Rarity _rarity, int _rank, double _quality = 0)
    {
        Part = _part;
        Rarity = _rarity;
        Rank = _rank;
        Quality = _quality;
        Value = Define.Power(_rank) * Define.RarityScales[(int)_rarity] * (1 + Define.QualityRate * _quality);
    }

    public int SellGold => Define.GetGold(Rarity == Rarity.Common ? 50 : 80, Rank);
    public string Name => $"{Define.RarityNames[(int)Rarity]} {Define.PartNames[(int)Part]}";
    public double CombatPower => Define.GetCombatPower(GetStat(Stat.Attack), GetStat(Stat.Hp), GetStat(Stat.Regen), GetStat(Stat.Defense));

    public string QualityText => Quality >= 0.9 ? $"<color=#FFD24A>최상급 {Quality * 100:0}%</color>" : $"<color=#{(Quality >= 0.7 ? "73FF8C" : "A8A3B5")}>품질 {Math.Floor(Quality * 100)}%</color>";

    public double GetStat(Stat _stat)
    {
        return GameManager.Instance.JobScale * Value * Define.StatScales[(int)_stat] * (Define.PartMainStats[(int)Part] == _stat ? 2 : 1);
    }

    public string GetStatText()
    {
        return string.Join("\n", Define.StatNames.Select((name, i) => $"{name} +{Define.Format(GetStat((Stat)i))}"));
    }
}
