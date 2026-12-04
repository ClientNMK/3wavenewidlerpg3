using UnityEngine;
using UnityEngine.UI;

public class UITraining : UIPopup
{
    // 수련, 전직 순서
    [SerializeField] Button[] tabButtons;
    [SerializeField] GameObject[] tabGroups;
    [SerializeField] GameObject[] tabDots;
    [SerializeField] Text levelText;
    [SerializeField] Image expFill;
    [SerializeField] Text expText;
    [SerializeField] Text titleText;
    // 공격력 10칸, 체력 10칸, 회복 10칸 순서
    [SerializeField] Image[] pips;
    [SerializeField] Text[] countTexts;
    [SerializeField] Text[] valueTexts;
    [SerializeField] Button[] trainButtons;
    [SerializeField] HoldButton[] holdButtons;
    [SerializeField] Transform[] rows;
    [SerializeField] Button trainAllButton;
    [SerializeField] Button promoteButton;
    [SerializeField] Text promoteText;

    static readonly Color gold = new Color(1, 0.8f, 0.35f);

    protected override void Awake()
    {
        base.Awake();
        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i;
            tabButtons[i].onClick.AddListener(() => SelectTab(index));
        }
        SelectTab(0);
        for (int i = 0; i < holdButtons.Length; i++)
        {
            Stat stat = (Stat)i;
            holdButtons[i].OnPress = () => Train(stat);
        }
        trainAllButton.onClick.AddListener(TrainAll);
        promoteButton.onClick.AddListener(Promote);
    }

    void SelectTab(int _index)
    {
        for (int i = 0; i < tabGroups.Length; i++)
        {
            tabGroups[i].SetActive(i == _index);
            tabButtons[i].image.color = i == _index ? Color.white : new Color(0.45f, 0.43f, 0.5f);
        }
    }

    void Train(Stat _stat)
    {
        GameManager.Instance.Train(_stat);
        ShowTrain((int)_stat);
    }

    void ShowTrain(int _index)
    {
        int points = GameManager.Instance.TrainPoints[_index];
        Transform pip = pips[(_index * Define.TrainMax + points - 1) / Define.PipPoint].transform;
        UIEffect.Instance.Punch(pip, 0.5f);

        // 한 칸을 채울 때마다 크게 알려준다.
        bool isMilestone = points % Define.PipPoint == 0;
        UIEffect.Instance.Burst(isMilestone ? Color.white : gold, isMilestone ? 16 : 3, pip.position, isMilestone ? 0.8f : 0.4f);
        if (isMilestone)
            UIEffect.Instance.Punch(rows[_index], 0.06f);
    }

    // 가장 적게 찍은 능력치부터 골고루 채운다.
    void TrainAll()
    {
        GameManager game = GameManager.Instance;
        bool[] isTrained = new bool[game.TrainPoints.Length];
        while (game.CanTrain)
        {
            int lowest = 0;
            for (int i = 1; i < game.TrainPoints.Length; i++)
                if (game.TrainPoints[i] < game.TrainPoints[lowest])
                    lowest = i;
            game.Train((Stat)lowest);
            isTrained[lowest] = true;
        }

        for (int i = 0; i < isTrained.Length; i++)
            if (isTrained[i])
                ShowTrain(i);
    }

    void Promote()
    {
        GameManager.Instance.Promote();
        UIEffect.Instance.Flash(gold, 0.5f);
        UIEffect.Instance.Burst(gold, 40, titleText.transform.position, 1.3f);
        UIEffect.Instance.ShowBanner($"수련 {GameManager.Instance.TrainStage + 1}단계 달성!", gold, null, 2.5f);
        UIEffect.Instance.Punch(titleText.transform, 0.4f);
        CameraShake.Instance.Shake(0.4f);
    }

    protected override void Refresh()
    {
        GameManager game = GameManager.Instance;
        levelText.text = $"Lv.{game.Level}";
        expFill.fillAmount = (float)(game.Exp / game.ExpToNext);
        expText.text = $"{Define.Format(System.Math.Floor(game.Exp))} / {Define.Format(System.Math.Ceiling(game.ExpToNext))}";
        titleText.text = $"수련 {game.TrainStage + 1}단계  ·  남은 포인트 <color=#FFD98A>{game.Points}</color>";

        string[] gains = new string[valueTexts.Length];
        for (int i = 0; i < valueTexts.Length; i++)
        {
            Stat stat = (Stat)i;
            int points = game.TrainPoints[i];
            bool isFull = points == Define.TrainMax;
            int pipCount = Define.TrainMax / Define.PipPoint;
            for (int j = 0; j < pipCount; j++)
                pips[i * pipCount + j].fillAmount = (float)points / Define.PipPoint - j;
            countTexts[i].text = $"{points} / {Define.TrainMax}";

            double value = game.GetBaseStat(stat);
            valueTexts[i].text = isFull ? FormatStat(value) : $"{FormatStat(value)}  <color=#73FF8C>+{FormatStat(game.GetTrainValue(stat))}</color>";
            trainButtons[i].interactable = game.Points > 0 && !isFull;
            gains[i] = $"{Define.StatNames[i]} +{FormatStat(game.GetPromoteValue(stat))}";
        }

        tabDots[0].SetActive(game.CanTrain || game.CanPromote);
        tabDots[1].SetActive(game.IsTrialReady);
        trainAllButton.interactable = game.CanTrain;
        promoteButton.interactable = game.CanPromote;
        promoteText.text = "승급하면  " + string.Join("  ·  ", gains);
    }

    // 한 칸에 조금씩 오르는 것이 보이도록 작은 값은 소수점까지 표시한다.
    string FormatStat(double _value)
    {
        return _value < 10 ? _value.ToString("0.###") : _value < 100 ? _value.ToString("0.##") : _value < 1000 ? _value.ToString("0.#") : Define.Format(_value);
    }
}
