using UnityEngine;
using UnityEngine.UI;

public class UIEquipInfoPopup : UIPopup
{
    [SerializeField] RarityFrame frame;
    [SerializeField] Image icon;
    [SerializeField] Text nameText;
    [SerializeField] Text statText;
    [SerializeField] Text powerText;
    [SerializeField] Text descriptionText;

    EquipPart part;

    public void Open(EquipPart _part)
    {
        part = _part;
        gameObject.SetActive(true);
    }

    protected override void Refresh()
    {
        int index = (int)part;
        Equipment item = GameManager.Instance.Equips[index];

        frame.Set(item?.Rarity);
        icon.sprite = GameManager.Instance.PartIcons[index];
        icon.color = item == null ? new Color(1, 1, 1, 0.2f) : Color.white;
        descriptionText.text = Define.PartDescriptions[index];

        if (item == null)
        {
            nameText.text = Define.PartNames[index];
            nameText.color = Color.white;
            statText.text = "비어 있음";
            powerText.text = "<size=32>보물 슬롯에서 같은 문양을 맞추면 얻을 수 있습니다</size>";
            return;
        }

        nameText.text = $"{item.Name}  Lv.{item.Rank}";
        nameText.color = Define.RarityColors[(int)item.Rarity];
        statText.text = item.GetStatText();
        powerText.text = $"전투력 +{Define.FormatPower(item.CombatPower)}  <size=32>{item.QualityText}</size>";
    }
}
