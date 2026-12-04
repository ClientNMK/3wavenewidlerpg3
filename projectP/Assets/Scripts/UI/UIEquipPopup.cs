using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIEquipPopup : MonoBehaviour
{
    [SerializeField] RarityFrame currentFrame;
    [SerializeField] Image currentIcon;
    [SerializeField] Text currentLevel;
    [SerializeField] Text currentName;
    [SerializeField] Text[] currentStats;
    [SerializeField] RarityFrame newFrame;
    [SerializeField] Image newIcon;
    [SerializeField] Text newLevel;
    [SerializeField] Text newName;
    [SerializeField] Text[] newStats;
    [SerializeField] Text diffText;
    [SerializeField] Button equipButton;
    [SerializeField] Button salvageButton;
    [SerializeField] Text salvageText;

    public bool IsEquip { get; private set; }

    private void Awake()
    {
        equipButton.onClick.AddListener(() =>
        {
            IsEquip = true;
            gameObject.SetActive(false);
        });
        salvageButton.onClick.AddListener(() =>
        {
            IsEquip = false;
            gameObject.SetActive(false);
        });
    }

    public IEnumerator CoShow(Equipment _item)
    {
        Equipment current = GameManager.Instance.Equips[(int)_item.Part];
        Sprite icon = GameManager.Instance.PartIcons[(int)_item.Part];
        SetCard(currentFrame, currentIcon, currentLevel, currentName, icon, _item.Part, current);
        SetCard(newFrame, newIcon, newLevel, newName, icon, _item.Part, _item);

        for (int i = 0; i < newStats.Length; i++)
        {
            double before = current?.GetStat((Stat)i) ?? 0;
            double after = _item.GetStat((Stat)i);
            currentStats[i].text = current == null ? "-" : Define.Format(before);
            newStats[i].text = Define.Format(after) + (after >= before ? " ▲" : " ▼");
            newStats[i].color = GetDiffColor(after - before);
        }

        double diff = _item.CombatPower - (current?.CombatPower ?? 0);
        double amount = System.Math.Abs(diff);
        diffText.text = (diff >= 0 ? "전투력 ▲ " : "전투력 ▼ ") + (amount < 1 ? "1 미만" : Define.FormatPower(amount));
        diffText.color = GetDiffColor(diff);
        salvageText.text = $"판매  <size=30>골드 +{_item.SellGold}</size>";

        gameObject.SetActive(true);
        yield return new WaitWhile(() => gameObject.activeSelf);
    }

    void SetCard(RarityFrame _frame, Image _icon, Text _level, Text _name, Sprite _sprite, EquipPart _part, Equipment _item)
    {
        _frame.Set(_item?.Rarity);
        _icon.sprite = _sprite;
        _icon.color = _item == null ? new Color(1, 1, 1, 0.2f) : Color.white;
        _level.text = _item == null ? "" : $"Lv.{_item.Rank}";
        string rarity = _item == null ? "비어 있음"
            : $"<color=#{ColorUtility.ToHtmlStringRGB(Define.RarityColors[(int)_item.Rarity])}>{Define.RarityNames[(int)_item.Rarity]}</color>";
        _name.text = $"<size=34>{rarity}</size>\n{Define.PartNames[(int)_part]}{(_item == null ? "" : $"  <size=30>{_item.QualityText}</size>")}";
    }

    Color GetDiffColor(double _diff)
    {
        return _diff >= 0 ? new Color(0.45f, 1, 0.55f) : new Color(1, 0.45f, 0.4f);
    }
}
