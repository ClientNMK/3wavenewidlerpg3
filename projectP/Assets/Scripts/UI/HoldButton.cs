using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 누르는 순간 한 번, 계속 누르고 있으면 점점 빠르게 반복한다.
public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] Button button;

    public Action OnPress = null;

    bool isHeld;
    float timer;
    float interval;

    private void OnDisable()
    {
        isHeld = false;
    }

    private void Update()
    {
        if (!isHeld || !button.interactable)
            return;

        timer -= Time.unscaledDeltaTime;
        if (timer > 0)
            return;

        interval = Mathf.Max(0.03f, interval * 0.85f);
        timer = interval;
        OnPress();
    }

    public void OnPointerDown(PointerEventData _eventData)
    {
        if (!button.interactable)
            return;

        isHeld = true;
        timer = 0.35f;
        interval = 0.14f;
        OnPress();
    }

    public void OnPointerUp(PointerEventData _eventData)
    {
        isHeld = false;
    }

    public void OnPointerExit(PointerEventData _eventData)
    {
        isHeld = false;
    }
}
