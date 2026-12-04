using UnityEngine;
using UnityEngine.UI;

public abstract class UIPopup : MonoBehaviour
{
    [SerializeField] Button[] closeButtons;

    protected virtual void Awake()
    {
        foreach (Button button in closeButtons)
            button.onClick.AddListener(() => gameObject.SetActive(false));
    }

    // 열려 있는 동안 전투와 자동 돌리기가 계속되므로 바뀐 값을 바로 반영한다.
    private void OnEnable()
    {
        GameManager.Instance.OnChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        GameManager.Instance.OnChanged -= Refresh;
    }

    protected abstract void Refresh();
}
