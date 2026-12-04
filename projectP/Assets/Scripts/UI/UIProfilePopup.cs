using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UIProfilePopup : UIPopup
{
    [SerializeField] Warrior warrior;
    [SerializeField] Witch witch;
    [SerializeField] Text powerText;
    [SerializeField] Text statText;
    [SerializeField] Text warriorText;
    [SerializeField] Text witchText;
    [SerializeField] Text progressText;

    protected override void Refresh()
    {
        GameManager game = GameManager.Instance;
        powerText.text = $"전투력 {Define.FormatPower(game.CombatPower)}";
        statText.text = string.Join("\n", Define.StatNames.Select((name, i) =>
            $"{name}  <color=#FFD98A>{Define.Format(game.GetStat((Stat)i))}</color>  <size=28><color=#A8A3B5>{((Stat)i == Stat.Defense ? "" : $"기본 {Define.Format(game.GetBaseStat((Stat)i))} + ")}장비 {Define.Format(game.GetEquipStat((Stat)i))}</color></size>"));
        warriorText.text = GetCharacterText(Job.Warrior, 1, warrior.AttackInterval);
        witchText.text = GetCharacterText(Job.Witch, Define.WitchAttackRate, witch.AttackInterval);
        progressText.text = $"세계의 탑 {BattleController.Instance.MaxStage}층  ·  보물 슬롯 Lv.{game.SlotRank}";
    }

    string GetCharacterText(Job _job, double _rate, float _interval)
    {
        int rank = GameManager.Instance.JobRanks[(int)_job];
        return $"<size=38><color=#FFD98A>{Define.JobNames[(int)_job]}{(rank > 0 ? $" {rank}차 전직" : "")}</color></size>\n공격력의 {_rate * 100:0}% 피해\n{_interval:0.#}초마다 공격";
    }
}
