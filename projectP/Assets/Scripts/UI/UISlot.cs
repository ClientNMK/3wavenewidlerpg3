using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UISlot : MonoBehaviour
{
    [SerializeField] RarityFrame[] cellFrames;
    [SerializeField] Image[] cellIcons;
    [SerializeField] Text messageText;
    [SerializeField] Button spinButton;
    [SerializeField] Text spinText;
    [SerializeField] Text soulText;
    [SerializeField] Button autoButton;
    [SerializeField] Image autoIcon;
    [SerializeField] Text autoText;
    [SerializeField] UISpinPopup spinPopup;
    [SerializeField] Button upgradeButton;
    [SerializeField] Text upgradeText;
    [SerializeField] GameObject upgradeDot;
    [SerializeField] UIUpgradePopup upgradePopup;
    [SerializeField] UIEquipPopup equipPopup;
    [SerializeField] Button oddsButton;
    [SerializeField] UIOddsPopup oddsPopup;
    [SerializeField] Transform[] equipTiles;

    public static readonly int[] SpinCounts = { 1, 5, 10, 30 };
    static readonly Color upgradeColor = new Color(0.78f, 0.55f, 1);
    static readonly Color goldColor = new Color(1, 0.85f, 0.45f);
    static readonly Color upColor = new Color(0.45f, 1, 0.55f);

    readonly EquipPart[] board = new EquipPart[9];
    bool isSpinning;
    bool isAuto;
    public int CountIndex { get; private set; }
    public bool CanSpin => GameManager.Instance.Soul >= SpinCounts[CountIndex];
    EquipPart[] testBoard;
    readonly List<GameObject> winLines = new();
    Coroutine lineRoutine;

    private void Start()
    {
        spinButton.onClick.AddListener(() => StartCoroutine(CoSpin()));
        upgradeButton.onClick.AddListener(() => upgradePopup.gameObject.SetActive(true));
        autoButton.onClick.AddListener(() =>
        {
            if (isAuto)
                SetAuto(false);
            else
                spinPopup.gameObject.SetActive(true);
        });
        oddsButton.onClick.AddListener(() => oddsPopup.gameObject.SetActive(true));
        GameManager.Instance.OnChanged += Refresh;
        GameManager.Instance.OnSlotUpgraded += ShowUpgraded;

        for (int i = 0; i < board.Length; i++)
            SetCell(i, (EquipPart)i);
        Refresh();
    }

    private void Update()
    {
        GameManager game = GameManager.Instance;
        if (isAuto && !isSpinning)
        {
            if (CanSpin)
                StartCoroutine(CoSpin());
            else
            {
                SetAuto(false);
                messageText.text = "잔향이 모자라 자동을 껐습니다";
            }
        }

        upgradeText.text = game.IsUpgrading ? $"강화 중\n{Define.FormatTime(game.UpgradeRemain)}" : $"강화\nLv.{game.SlotRank}";
        if (isAuto)
            autoIcon.transform.Rotate(0, 0, -220 * Time.deltaTime);
    }

    public void SetAuto(bool _isAuto)
    {
        isAuto = _isAuto;
        Refresh();
    }

    public void SetCount(int _index)
    {
        CountIndex = _index;
        Refresh();
    }

    void ShowUpgraded()
    {
        UIEffect.Instance.Burst(upgradeColor, 20, cellIcons[4].transform.position);
        UIEffect.Instance.ShowBanner($"보물 슬롯 Lv.{GameManager.Instance.SlotRank}", upgradeColor);
        foreach (RarityFrame frame in cellFrames)
            UIEffect.Instance.Punch(frame.transform, 0.12f);
    }

    void Refresh()
    {
        GameManager game = GameManager.Instance;
        spinButton.interactable = !isSpinning && !isAuto && CanSpin;
        spinText.text = $"돌리기  <size=34><color=#FFD98A>{SpinCounts[CountIndex]}회</color></size>";
        soulText.color = CanSpin ? new Color(0.63f, 0.87f, 1) : new Color(1, 0.54f, 0.48f);

        upgradeDot.SetActive(game.CanUpgrade || game.CanLevelUpSlot);
        autoIcon.color = autoText.color = isAuto ? new Color(1, 0.85f, 0.45f) : new Color(0.62f, 0.6f, 0.7f);
    }

    void SetCell(int _index, EquipPart _part)
    {
        board[_index] = _part;
        cellIcons[_index].sprite = GameManager.Instance.PartIcons[(int)_part];
        cellIcons[_index].color = Define.PartColors[(int)_part];
    }

    IEnumerator CoSpin()
    {
        isSpinning = true;
        GameManager game = GameManager.Instance;
        int count = SpinCounts[CountIndex];

        int gold = 0;
        int soul = 0;
        double exp = 0;
        int[] rarityCounts = new int[Define.RarityNames.Length];
        List<Equipment> items = new();
        EquipPart[] bestBoard = null;
        List<SlotPrize> bestPrizes = null;
        SlotPrize best = null;

        for (int n = 0; n < count; n++)
        {
            EquipPart[] result = testBoard ?? board.Select(_ => (EquipPart)Random.Range(0, Define.PartNames.Length)).ToArray();
            testBoard = null;
            List<SlotPrize> prizes = SlotBoard.Evaluate(result);
            if (prizes.Count == 0)
            {
                gold += Define.GetGold(Define.MissGold, game.SlotRank);
                exp += Define.MissExp;
            }

            bool isBest = bestBoard == null;
            foreach (SlotPrize prize in prizes)
            {
                exp += Define.RarityExps[(int)prize.Rarity];
                if (best == null || prize.Score > best.Score)
                {
                    best = prize;
                    isBest = true;
                }

                if (prize.Part == EquipPart.SoulPouch)
                {
                    soul += Define.PouchSouls[(int)prize.Rarity];
                    continue;
                }
                if (prize.Part == EquipPart.GoldPouch)
                {
                    gold += Define.GetGold(Define.PouchGolds[(int)prize.Rarity], game.SlotRank);
                    continue;
                }

                rarityCounts[(int)prize.Rarity]++;
                gold += Collect(items, new Equipment(prize.Part, prize.Rarity, game.SlotRank, Random.value), count == 1);

                foreach (EquipPart part in GetWeakestParts(items, prize.Part, prize.BonusCount))
                {
                    rarityCounts[(int)Rarity.Myth]++;
                    gold += Collect(items, new Equipment(part, Rarity.Myth, game.SlotRank, Random.value), count == 1);
                }
            }

            if (isBest)
            {
                bestBoard = result;
                bestPrizes = prizes;
            }
        }

        game.AddSoul(-count);
        messageText.text = "";
        foreach (RarityFrame frame in cellFrames)
            frame.Set(null);
        ClearLines();

        // 희귀 이상이면 마지막 열을 늦게 멈춘다.
        float[] stopTimes = { 0.3f, 0.45f, best != null && best.Rarity > Rarity.Common ? 1.2f : 0.6f };
        float time = 0;
        for (int column = 0; column < 3; column++)
        {
            while (time < stopTimes[column])
            {
                for (int i = 0; i < board.Length; i++)
                    if (i % 3 >= column)
                        SetCell(i, (EquipPart)Random.Range(0, Define.PartNames.Length));
                yield return new WaitForSeconds(0.05f);
                time += 0.05f;
            }
            for (int i = column; i < board.Length; i += 3)
            {
                SetCell(i, bestBoard[i]);
                UIEffect.Instance.Punch(cellIcons[i].transform, 0.2f);
            }
        }

        foreach (SlotPrize prize in bestPrizes.OrderBy(prize => prize.Rarity))
            foreach (int cell in prize.Cells)
            {
                cellFrames[cell].Set(prize.Rarity);
                UIEffect.Instance.Punch(cellFrames[cell].transform, 0.2f);
            }

        lineRoutine = StartCoroutine(CoDrawLines(bestPrizes));

        exp *= game.ExpScale;
        messageText.text = GetMessage(count, best == null, soul, gold, exp, rarityCounts, items);
        // 레벨 업 배너가 당첨 배너를 덮지 않게 먼저 준다.
        game.AddExp(exp);
        UIInGame.Instance.ShowExp(cellIcons[4].transform.position);
        if (best != null)
            ShowRarity(best.Part, best.Rarity, best.BonusCount);
        if (soul > 0)
            GainSoul(soul, cellIcons[1].transform.position);
        if (gold > 0)
            GainGold(gold, cellIcons[4].transform.position);
        yield return new WaitForSeconds(best == null ? 0.2f : best.Rarity == Rarity.Myth ? 2 + best.BonusCount * 0.8f : 0.5f);

        foreach (Equipment item in items)
            yield return CoReward(item);

        isSpinning = false;
        Refresh();
    }

    void ClearLines()
    {
        if (lineRoutine != null)
            StopCoroutine(lineRoutine);
        foreach (GameObject line in winLines)
            Destroy(line);
        winLines.Clear();
    }

    // 당첨된 줄을 희귀도가 낮은 것부터 하나씩 긋고, 다음에 돌릴 때까지 남겨 둔다.
    IEnumerator CoDrawLines(List<SlotPrize> _prizes)
    {
        foreach (SlotPrize prize in _prizes.OrderBy(prize => prize.Rarity))
            for (int i = 0; i < prize.Lines.Length; i++)
            {
                int[] cells = prize.Lines[i];
                Vector3 from = cellFrames[cells[0]].transform.localPosition;
                Vector3 to = cellFrames[cells[^1]].transform.localPosition;
                Color color = prize.Rarity == Rarity.Myth ? Color.HSVToRGB(i / 8f, 0.55f, 1) : Define.RarityColors[(int)prize.Rarity];
                RectTransform line = CreateLine(from, (to - from).normalized, Color.Lerp(color, Color.white, 0.25f));

                // 양 끝 칸의 중심에서 48씩 더 나가게 긋는다.
                float length = Vector3.Distance(from, to) + 96;
                for (float time = 0; time < 0.09f; time += Time.deltaTime)
                {
                    line.sizeDelta = new Vector2(length * time / 0.09f, 9);
                    yield return null;
                }
                line.sizeDelta = new Vector2(length, 9);
            }
    }

    RectTransform CreateLine(Vector3 _from, Vector3 _direction, Color _color)
    {
        Image line = new GameObject("WinLine", typeof(RectTransform)).AddComponent<Image>();
        winLines.Add(line.gameObject);
        line.color = _color;
        line.raycastTarget = false;

        Outline outline = line.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.05f, 0.04f, 0.08f, 0.8f);
        outline.effectDistance = new Vector2(3, -3);

        RectTransform rect = line.rectTransform;
        rect.SetParent(transform, false);
        rect.pivot = new Vector2(0, 0.5f);
        rect.localPosition = _from - _direction * 48;
        rect.localRotation = Quaternion.FromToRotation(Vector3.right, _direction);
        return rect;
    }

    // 한 번만 돌리면 모두 남기고, 묶음이면 부위마다 지금보다 좋은 장비 하나만 남긴다. 나머지를 판 골드를 돌려준다.
    int Collect(List<Equipment> _items, Equipment _item, bool _isSingle)
    {
        if (_isSingle)
        {
            _items.Add(_item);
            return 0;
        }

        int index = _items.FindIndex(item => item.Part == _item.Part);
        if (!GameManager.Instance.IsBetter(_item) || index >= 0 && _items[index].Value >= _item.Value)
            return _item.SellGold;

        if (index < 0)
        {
            _items.Add(_item);
            return 0;
        }

        int gold = _items[index].SellGold;
        _items[index] = _item;
        return gold;
    }

    // 이번에 얻을 장비까지 합쳐 가장 약한 부위부터 고른다. 빈 칸이 가장 먼저다.
    List<EquipPart> GetWeakestParts(List<Equipment> _items, EquipPart _except, int _count)
    {
        return Enumerable.Range(0, equipTiles.Length).Select(i => (EquipPart)i)
            .Where(part => part != _except)
            .OrderBy(part => _items.Where(item => item.Part == part).Append(GameManager.Instance.Equips[(int)part])
                .Max(item => item?.Value ?? 0))
            .Take(_count).ToList();
    }

    string GetMessage(int _count, bool _isMiss, int _soul, int _gold, double _exp, int[] _rarityCounts, List<Equipment> _items)
    {
        List<string> parts = new();
        if (_count == 1)
            parts.AddRange(_isMiss ? new[] { "꽝" } : _items.Select(item => item.Name));
        for (int i = _rarityCounts.Length - 1; i >= 0; i--)
            if (_count > 1 && _rarityCounts[i] > 0)
                parts.Add($"{Define.RarityNames[i]} {_rarityCounts[i]}");
        if (_soul > 0)
            parts.Add($"잔향 +{Define.Format(_soul)}");
        if (_gold > 0)
            parts.Add($"골드 +{Define.Format(_gold)}");
        parts.Add($"경험치 +{Define.Format(_exp)}");
        return (_count > 1 ? $"{_count}회: " : "") + string.Join(" · ", parts);
    }

    IEnumerator CoReward(Equipment _item)
    {
        // 화면에 나온 같은 문양에서, 없으면 가운데에서 날아간다.
        int cell = System.Array.IndexOf(board, _item.Part);
        Vector3 position = cellIcons[cell < 0 ? 4 : cell].transform.position;

        bool isEquip = GameManager.Instance.IsBetter(_item);
        if (!isAuto)
        {
            yield return equipPopup.CoShow(_item);
            isEquip = equipPopup.IsEquip;
        }

        if (isEquip)
            yield return CoEquip(_item, position);
        else
            GainGold(_item.SellGold, position);
    }

    void ShowRarity(EquipPart _part, Rarity _rarity, int _bonus = 0)
    {
        if (_rarity == Rarity.Common)
            return;

        // 주머니는 한 줄만 맞아도 배너를 띄운다.
        bool isEquip = (int)_part < Define.EquipCount;
        string name = isEquip ? $"{Define.RarityNames[(int)_rarity]} {Define.PartNames[(int)_part]}" : Define.PartNames[(int)_part];
        Sprite icon = GameManager.Instance.PartIcons[(int)_part];
        if (_rarity == Rarity.Myth)
        {
            string message = !isEquip || _bonus == 0 ? $"{name}!" : _bonus == 2 ? "천지개벽! 신화 3개" : "쌍둥이 신화!";
            UIEffect.Instance.ShowMyth(message, icon, cellIcons[4].transform.position, 1 + _bonus);
            return;
        }

        int rarity = (int)_rarity;
        Color color = isEquip ? Define.RarityColors[rarity] : Define.PartColors[(int)_part];
        UIEffect.Instance.Burst(color, rarity * 12, cellIcons[4].transform.position);
        if (isEquip && _rarity == Rarity.Uncommon)
            return;

        UIEffect.Instance.Flash(color, 0.12f * rarity);
        UIEffect.Instance.ShowBanner($"{name}!", color, icon);
        CameraShake.Instance.Shake(0.1f * rarity);
    }

    IEnumerator CoEquip(Equipment _item, Vector3 _position)
    {
        GameManager game = GameManager.Instance;
        Transform tile = equipTiles[(int)_item.Part];
        yield return UIEffect.Instance.CoFly(game.PartIcons[(int)_item.Part], Color.white, 150, _position, tile.position);
        UIEffect.Instance.Punch(tile, 0.2f);

        double prevPower = game.CombatPower;
        game.Equip(_item);
        UIEffect.Instance.Burst(Define.RarityColors[(int)_item.Rarity], 8, tile.position);

        double diff = game.CombatPower - prevPower;
        if (System.Math.Abs(diff) < 1)
            yield break;

        UIEffect.Instance.FloatText((diff >= 0 ? "전투력 ▲ " : "전투력 ▼ ") + Define.FormatPower(System.Math.Abs(diff)),
            diff >= 0 ? upColor : new Color(1, 0.45f, 0.4f), 72, messageText.transform.position);
    }

    void GainSoul(int _value, Vector3 _position)
    {
        GameManager.Instance.AddSoul(_value);
        UIInGame.Instance.ShowSoul(_position, Mathf.Min(_value, 10));
        UIEffect.Instance.FloatText($"잔향 +{Define.Format(_value)}", new Color(0.63f, 0.87f, 1), 40, _position);
    }

    void GainGold(int _value, Vector3 _position)
    {
        GameManager.Instance.AddGold(_value);
        UIInGame.Instance.ShowGold(_position, _value);
        UIEffect.Instance.FloatText($"골드 +{Define.Format(_value)}", goldColor, 40, _position);
    }

    // 다음 한 번의 결과를 정한다. GameManager의 테스트 메뉴에서 사용
    public void SetTestBoard(EquipPart[] _board)
    {
        testBoard = _board;
    }

    // GameManager의 테스트 메뉴에서 사용
    public IEnumerator CoTestEquip(Equipment _item)
    {
        yield return new WaitWhile(() => isSpinning);
        isSpinning = true;
        ShowRarity(_item.Part, _item.Rarity);
        yield return new WaitForSeconds(2);
        yield return CoEquip(_item, cellIcons[4].transform.position);
        isSpinning = false;
        Refresh();
    }
}
