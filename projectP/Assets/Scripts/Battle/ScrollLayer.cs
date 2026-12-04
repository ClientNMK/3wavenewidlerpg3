using UnityEngine;

// 자식들을 spacing 간격으로 나열해 두면 달리는 동안 왼쪽으로 반복해 흐른다.
public class ScrollLayer : MonoBehaviour
{
    [SerializeField] float ratio;
    [SerializeField] float spacing;

    private void Update()
    {
        transform.localPosition += Vector3.left * BattleController.Instance.ScrollSpeed * ratio * Time.deltaTime;
        if (transform.localPosition.x <= -spacing)
            transform.localPosition += Vector3.right * spacing;
    }
}
