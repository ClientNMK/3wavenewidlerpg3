using UnityEngine;
using UnityEngine.UI;

public class RarityFrame : MonoBehaviour
{
    [SerializeField] Image image;
    // 안쪽까지 희귀도 색으로 채우는 칸에만 연결한다.
    [SerializeField] Image fill;
    [SerializeField] Color emptyColor;

    bool isMyth;

    private void Update()
    {
        if (isMyth)
            SetColor(Color.HSVToRGB(Mathf.Repeat(Time.time * 0.5f, 1), 0.6f, 1));
    }

    public void Set(Rarity? _rarity)
    {
        isMyth = _rarity == Rarity.Myth;
        SetColor(_rarity == null ? emptyColor : Define.RarityColors[(int)_rarity]);
    }

    void SetColor(Color _color)
    {
        image.color = _color;
        if (fill != null)
            fill.color = Color.Lerp(Color.black, _color, 0.55f);
    }
}
