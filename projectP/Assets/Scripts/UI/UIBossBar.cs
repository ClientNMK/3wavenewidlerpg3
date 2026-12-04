using UnityEngine;
using UnityEngine.UI;

public class UIBossBar : MonoBehaviour
{
    [SerializeField] Text nameText;
    [SerializeField] Image hpFill;
    [SerializeField] Image hpTrail;
    [SerializeField] Text hpText;
    [SerializeField] Image timeFill;

    private void Update()
    {
        // 시간이 다 되면 고블린 대장이 먼저 사라지고 화면이 잠시 남는다.
        Monster boss = BattleController.Instance.Boss;
        if (boss != null)
        {
            nameText.text = BattleController.Instance.BossName;
            hpFill.fillAmount = boss.HpRatio;
            hpTrail.fillAmount = boss.TrailRatio;
            hpText.text = $"{Mathf.CeilToInt(boss.HpRatio * 100)}%";
        }

        float time = BattleController.Instance.BossTime;
        float blink = time < 10 ? Mathf.Sin(Time.time * 12) * 0.5f + 0.5f : 0;
        timeFill.fillAmount = time / BattleController.Instance.BossTimeLimit;
        timeFill.color = time < 10 ? Color.Lerp(new Color(1, 0.25f, 0.2f), new Color(1, 0.7f, 0.6f), blink) : new Color(1, 0.8f, 0.35f);
    }
}
