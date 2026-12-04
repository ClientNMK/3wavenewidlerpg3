using UnityEngine;
using UnityEngine.UI;

// 성장 창의 전직 탭. 배열은 전사, 마녀 순서
public class UIJob : UIPopup
{
    [SerializeField] GameObject popup;
    [SerializeField] Text[] rankTexts;
    [SerializeField] Text[] skillTexts;
    [SerializeField] Text[] nextTexts;
    [SerializeField] Text[] trialTexts;
    [SerializeField] Button[] trialButtons;

    protected override void Awake()
    {
        base.Awake();
        for (int i = 0; i < trialButtons.Length; i++)
        {
            Job job = (Job)i;
            trialButtons[i].onClick.AddListener(() =>
            {
                BattleController.Instance.RequestTrial(job);
                popup.SetActive(false);
            });
        }
    }

    protected override void Refresh()
    {
        GameManager game = GameManager.Instance;
        for (int i = 0; i < rankTexts.Length; i++)
        {
            int rank = game.JobRanks[i];
            rankTexts[i].text = $"{Define.JobNames[i]}  <color=#FFD98A>{(rank > 0 ? $"{rank}차 전직" : "전직 전")}</color>";
            skillTexts[i].text = Define.SkillTexts[i][Mathf.Min(rank, 1)];
            nextTexts[i].text = $"전투력 {Define.FormatPower(game.CombatPower)} → <color=#73FF8C>{Define.FormatPower(game.CombatPower * Define.JobScale)}</color>\n"
                + (rank > 0 ? "" : $"<color=#73FF8C>{(i == 0 ? "회전 베기가 두 번 돈다" : "파이어볼을 두 발 쏜다")}</color>");
            trialTexts[i].text = $"권장 전투력 <color={(game.CanTrial((Job)i) ? "#73FF8C" : "#FF7366")}>{Define.FormatPower(game.GetTrialPower((Job)i))}</color>";
            trialButtons[i].interactable = BattleController.Instance.TrialJob == null;
        }
    }
}
