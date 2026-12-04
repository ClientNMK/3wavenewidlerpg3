using UnityEngine;

public class FadeEffect : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] float duration;
    [SerializeField] float growth;
    [SerializeField] float turn;

    private void Update()
    {
        Color color = spriteRenderer.color;
        color.a -= Time.deltaTime / duration;
        spriteRenderer.color = color;
        transform.localScale += Vector3.one * growth * Time.deltaTime;
        transform.Rotate(0, 0, turn * Time.deltaTime);

        if (color.a <= 0)
            Destroy(gameObject);
    }
}
