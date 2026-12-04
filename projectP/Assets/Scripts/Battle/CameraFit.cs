using UnityEngine;

// 하단 UI 위쪽을 모두 전투 화면으로 쓰고, 어떤 화면 비율에서도 보이는 가로 길이를 같게 맞춘다.
public class CameraFit : MonoBehaviour
{
    [SerializeField] Camera target;
    [SerializeField] float panelHeight;
    [SerializeField] float viewWidth;
    [SerializeField] float bottomY;

    private void Awake()
    {
        Fit(Screen.width, Screen.height);
    }

    public void Fit(int _width, int _height)
    {
        // CanvasScaler의 기준 해상도 1080x1920, Expand와 같은 배율
        float scale = Mathf.Min(_width / 1080f, _height / 1920f);
        float panelRatio = panelHeight * scale / _height;
        target.rect = new Rect(0, panelRatio, 1, 1 - panelRatio);

        float size = viewWidth / 2 * _height * (1 - panelRatio) / _width;
        target.orthographicSize = size;
        transform.position = new Vector3(0, bottomY + size, -10);
    }
}
