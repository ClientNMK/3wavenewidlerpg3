using System;
using UnityEngine;
using UnityEngine.UI;

public class UIUpgradePopup : UIPopup
{
    [SerializeField] Text rankText;
    [SerializeField] Text goldText;
    [SerializeField] Text hourglassText;
    [SerializeField] Text statText;
    [SerializeField] Image[] stepFills;
    [SerializeField] Text stepText;
    [SerializeField] GameObject payGroup;
    [SerializeField] Button payButton;
    [SerializeField] Text payText;
    [SerializeField] GameObject payDot;
    [SerializeField] GameObject timeGroup;
    [SerializeField] Button useButton;
    [SerializeField] Button useAllButton;
    [SerializeField] Text useAllText;
    [SerializeField] Button levelUpButton;
    [SerializeField] GameObject levelUpDot;

    static readonly Color paidColor = new Color(0.66f, 0.38f, 0.95f);
    static readonly Color goldColor = new Color(1, 0.75f, 0.25f);

    int NeedCount => (int)Math.Ceiling(GameManager.Instance.UpgradeRemain.TotalMinutes / Define.HourglassMinutes);

    protected override void Awake()
    {
        base.Awake();
        payButton.onClick.AddListener(Pay);
        useButton.onClick.AddListener(() => Use(1));
        useAllButton.onClick.AddListener(() => Use(Math.Min(NeedCount, GameManager.Instance.Hourglass)));
        levelUpButton.onClick.AddListener(LevelUp);
    }

    private void Update()
    {
        // 강화 중에는 세 칸이 시간을, 아니면 넣은 골드와 다음 칸에 모인 골드를 보여준다.
        GameManager game = GameManager.Instance;
        float progress = game.IsUpgrading ? (1 - (float)(game.UpgradeRemain / game.UpgradeTime)) * stepFills.Length
            : game.UpgradeStep + Mathf.Min(1, (float)game.Gold / game.UpgradeGold);
        for (int i = 0; i < stepFills.Length; i++)
        {
            stepFills[i].fillAmount = progress - i;
            stepFills[i].color = game.IsUpgrading || i < game.UpgradeStep ? paidColor
                : game.CanUpgrade ? goldColor : new Color(0.5f, 0.38f, 0.2f);
        }

        stepText.text = game.IsUpgrading ? Define.FormatTime(game.UpgradeRemain) : $"{game.UpgradeStep} / {stepFills.Length}";
        if (game.IsUpgrading)
            useAllText.text = game.Hourglass >= NeedCount ? $"바로 끝내기 ({NeedCount}개)" : "모두 쓰기";
    }

    void Pay()
    {
        GameManager game = GameManager.Instance;
        int step = game.UpgradeStep;
        game.PayUpgrade();
        UIEffect.Instance.Burst(game.IsUpgrading ? paidColor : goldColor, game.IsUpgrading ? 24 : 10, stepFills[step].transform.position, 0.6f);
        if (game.IsUpgrading)
            UIEffect.Instance.ShowBanner("보물 슬롯 강화 시작", paidColor);
    }

    void LevelUp()
    {
        GameManager.Instance.LevelUpSlot();
        UIEffect.Instance.Burst(goldColor, 24, rankText.transform.position, 0.8f);
        UIEffect.Instance.Punch(rankText.transform, 0.3f);
    }

    void Use(int _count)
    {
        GameManager.Instance.UseHourglass(_count);
        UIEffect.Instance.Punch(stepText.transform, 0.3f);
    }

    protected override void Refresh()
    {
        GameManager game = GameManager.Instance;
        double power = Define.Power(game.SlotRank + 1) / Define.Power(game.SlotRank) - 1;
        rankText.text = $"Lv.{game.SlotRank} → {game.SlotRank + 1}";
        goldText.text = Define.Format(game.Gold);
        hourglassText.text = game.Hourglass.ToString("N0");
        int pouchGold = Define.PouchGolds[(int)Rarity.Uncommon];
        statText.text = $"<color=#73FF8C>+{power * 100:0.#}%</color>\n<color=#73FF8C>+{(Define.ExpGrowth - 1) * 100:0.#}%</color>\n"
            + $"{Define.Format(Define.GetGold(pouchGold, game.SlotRank))} → <color=#73FF8C>{Define.Format(Define.GetGold(pouchGold, game.SlotRank + 1))}</color>\n"
            + (game.UpgradeTime == TimeSpan.Zero ? "바로" : Define.FormatTime(game.UpgradeTime));

        payGroup.SetActive(!game.IsUpgrading);
        payButton.interactable = game.CanUpgrade;
        payDot.SetActive(game.CanUpgrade);
        payText.text = game.CanLevelUpSlot ? "골드 넣기 완료" : $"골드 {Define.Format(game.UpgradeGold)} 넣기";
        timeGroup.SetActive(game.IsUpgrading);
        useButton.interactable = useAllButton.interactable = game.Hourglass > 0;
        levelUpButton.interactable = game.CanLevelUpSlot;
        levelUpDot.SetActive(game.CanLevelUpSlot);
    }
}
