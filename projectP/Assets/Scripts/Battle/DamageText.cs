using UnityEngine;

public class DamageText : MonoBehaviour
{
    [SerializeField] TextMesh text;

    public void Setup(double _damage, Color _color)
    {
        text.text = Define.Format(System.Math.Ceiling(_damage));
        text.color = _color;
        Destroy(gameObject, 0.6f);
    }

    private void Update()
    {
        transform.position += Vector3.up * Time.deltaTime;
    }
}
