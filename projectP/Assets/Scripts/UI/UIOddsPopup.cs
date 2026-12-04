using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UIOddsPopup : UIPopup
{
    [SerializeField] Text nameText;
    [SerializeField] Text conditionText;
    [SerializeField] Text oddsText;
    [SerializeField] Text pouchSoulText;
    [SerializeField] Text pouchGoldText;
    [SerializeField] Text pouchOddsText;

    protected override void Refresh()
    {
        nameText.text = string.Join("\n", Define.RarityNames.Select((name, i) =>
            $"<color=#{ColorUtility.ToHtmlStringRGB(Define.RarityColors[i])}>{name}</color>"));
        conditionText.text = string.Join("\n", Define.RarityConditions);
        oddsText.text = string.Join("\n", Define.RarityOdds.Select(odds => $"{odds:0.####}%"));
        pouchSoulText.text = string.Join("\n", Define.PouchSouls.Select(soul => soul.ToString("N0")));
        pouchGoldText.text = string.Join("\n", Define.PouchGolds.Select(gold => Define.Format(Define.GetGold(gold, GameManager.Instance.SlotRank))));
        pouchOddsText.text = string.Join("\n", Define.PouchOdds.Select(odds => $"{odds:0.#####}%"));
    }
}
