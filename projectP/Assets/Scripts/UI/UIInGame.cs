using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIInGame : MonoBehaviour
{
    static UIInGame _instance = null;
    static public UIInGame Instance { get { return _instance; } }

    [SerializeField] Text levelText;
    [SerializeField] Image expFill;
    [SerializeField] Text powerText;
    [SerializeField] Text soulText;
    [SerializeField] Text goldText;
    [SerializeField] Sprite goldSprite;
    [SerializeField] Button profileButton;
    [SerializeField] UIProfilePopup profilePopup;

    [SerializeField] GameObject stageGroup;
    [SerializeField] GameObject bossBar;
    [SerializeField] Text stageText;
    // 일반 구간들과 마지막 고블린 대장
    [SerializeField] Image[] waveIcons;
    [SerializeField] Sprite checkSprite;
    [SerializeField] Sprite monsterSprite;
    [SerializeField] Sprite bossSprite;
    [SerializeField] Button bossButton;
    [SerializeField] Text bossText;

    [SerializeField] RarityFrame[] equipFrames;
    [SerializeField] Image[] equipIcons;
    [SerializeField] Text[] equipTexts;
    [SerializeField] Button[] equipButtons;
    [SerializeField] UIEquipInfoPopup equipInfoPopup;

    [SerializeField] Button trainingButton;
    [SerializeField] GameObject trainingDot;
    [SerializeField] UITraining trainingPopup;
    [SerializeField] Button[] lockedButtons;

    double prevPower;

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        bossButton.onClick.AddListener(BattleController.Instance.RequestBoss);
        profileButton.onClick.AddListener(() => profilePopup.gameObject.SetActive(true));
        trainingButton.onClick.AddListener(() => trainingPopup.gameObject.SetActive(true));
        foreach (Button button in lockedButtons)
            button.onClick.AddListener(() => UIEffect.Instance.ShowBanner("아직 준비 중입니다", new Color(0.7f, 0.68f, 0.78f)));
        for (int i = 0; i < equipButtons.Length; i++)
        {
            EquipPart part = (EquipPart)i;
            equipButtons[i].onClick.AddListener(() => equipInfoPopup.Open(part));
        }
        GameManager.Instance.OnChanged += Refresh;
        prevPower = GameManager.Instance.CombatPower;
        Refresh();
    }

    public void ShowSoul(Vector3 _position, int _count)
    {
        for (int i = 0; i < _count; i++)
            StartCoroutine(CoFlySoul(_position));
    }

    IEnumerator CoFlySoul(Vector3 _position)
    {
        yield return UIEffect.Instance.CoFlyGlow(new Color(0.5f, 0.85f, 1), _position, soulText.transform.position);
        UIEffect.Instance.Punch(soulText.transform, 0.2f);
    }

    // 금액이 커도 동전은 10개까지만 날린다.
    public void ShowGold(Vector3 _position, int _value)
    {
        for (int i = 0; i < Mathf.Clamp(_value / 20, 1, 10); i++)
            StartCoroutine(CoFlyGold(_position));
    }

    public void ShowExp(Vector3 _position)
    {
        for (int i = 0; i < 3; i++)
            StartCoroutine(CoFlyExp(_position));
    }

    IEnumerator CoFlyExp(Vector3 _position)
    {
        yield return UIEffect.Instance.CoFlyGlow(new Color(0.35f, 0.75f, 1), _position, levelText.transform.position);
        UIEffect.Instance.Punch(levelText.transform, 0.1f);
    }

    IEnumerator CoFlyGold(Vector3 _position)
    {
        yield return UIEffect.Instance.CoFly(goldSprite, Color.white, 44, _position, goldText.transform.position);
        UIEffect.Instance.Punch(goldText.transform, 0.12f);
    }

    void Refresh()
    {
        GameManager game = GameManager.Instance;
        BattleController battle = BattleController.Instance;

        levelText.text = $"Lv.{game.Level}  <size=28><color=#B8B2C6>수련 {game.TrainStage + 1}단계</color></size>";
        expFill.fillAmount = (float)(game.Exp / game.ExpToNext);
        powerText.text = Define.FormatPower(game.CombatPower);
        if (game.CombatPower > prevPower)
            UIEffect.Instance.Punch(powerText.transform, 0.3f);
        prevPower = game.CombatPower;
        soulText.text = game.Soul.ToString("N0");
        goldText.text = Define.Format(game.Gold);

        stageGroup.SetActive(!battle.IsBossFight);
        bossBar.SetActive(battle.IsBossFight);
        stageText.text = $"세계의 탑 {battle.Stage}층" + (battle.IsBossFailed ? "  <size=28><color=#99CCFF>사냥 중</color></size>" : "");
        for (int i = 0; i < waveIcons.Length; i++)
            SetWaveIcon(waveIcons[i], i, battle.Wave);
        bossButton.gameObject.SetActive(battle.IsBossFailed && battle.TrialJob == null);
        bossText.text = battle.Stage < battle.MaxStage ? $"{battle.MaxStage}층 보스 도전" : "보스 도전";

        for (int i = 0; i < equipTexts.Length; i++)
        {
            Equipment item = game.Equips[i];
            equipFrames[i].Set(item?.Rarity);
            equipIcons[i].color = item == null ? new Color(1, 1, 1, 0.3f) : Color.white;
            equipTexts[i].text = item == null ? "" : $"Lv.{item.Rank}";
        }

        trainingDot.SetActive(game.CanTrain || game.CanPromote || game.IsTrialReady);
    }

    void SetWaveIcon(Image _icon, int _index, int _wave)
    {
        bool isBoss = _index == Define.WaveCount;
        _icon.sprite = _index < _wave ? checkSprite : isBoss ? bossSprite : monsterSprite;
        _icon.color = _index < _wave ? Color.white : isBoss ? new Color(1, 0.4f, 0.35f)
            : _index == _wave ? new Color(1, 0.85f, 0.45f) : new Color(0.55f, 0.53f, 0.62f);
        _icon.transform.localScale = Vector3.one * (_index == _wave ? 1.35f : 1);
    }
}
