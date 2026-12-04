using UnityEngine;
using UnityEngine.UI;

public class UISpinPopup : UIPopup
{
    [SerializeField] UISlot slot;
    // UISlot.SpinCounts 순서와 일치해야 한다.
    [SerializeField] Button[] countButtons;
    [SerializeField] Text[] countTexts;
    [SerializeField] Button autoButton;

    protected override void Awake()
    {
        base.Awake();
        for (int i = 0; i < countButtons.Length; i++)
        {
            int index = i;
            countButtons[i].onClick.AddListener(() =>
            {
                slot.SetCount(index);
                Refresh();
            });
        }
        autoButton.onClick.AddListener(() =>
        {
            slot.SetAuto(true);
            gameObject.SetActive(false);
        });
    }

    protected override void Refresh()
    {
        for (int i = 0; i < countButtons.Length; i++)
        {
            bool isSelected = i == slot.CountIndex;
            countButtons[i].image.color = isSelected ? Color.white : new Color(0.4f, 0.4f, 0.45f);
            countTexts[i].text = $"{UISlot.SpinCounts[i]}회";
            countTexts[i].color = isSelected ? new Color(1, 0.85f, 0.54f) : new Color(0.66f, 0.64f, 0.71f);
        }
        autoButton.interactable = slot.CanSpin;
    }
}
