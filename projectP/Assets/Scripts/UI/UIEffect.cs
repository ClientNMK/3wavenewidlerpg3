using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class UIEffect : MonoBehaviour
{
    static UIEffect _instance = null;
    static public UIEffect Instance { get { return _instance; } }

    [SerializeField] Image imagePrefab;
    [SerializeField] Text textPrefab;
    [SerializeField] Sprite glowSprite;
    [SerializeField] Image flash;
    [SerializeField] CanvasGroup banner;
    [SerializeField] Image bannerLine;
    [SerializeField] Image bannerIcon;
    [SerializeField] Text bannerText;

    Coroutine bannerRoutine;

    private void Awake()
    {
        _instance = this;
    }

    IEnumerator CoTween(float _duration, Action<float> _onUpdate)
    {
        for (float time = 0; time < _duration; time += Time.deltaTime)
        {
            _onUpdate(time / _duration);
            yield return null;
        }
        _onUpdate(1);
    }

    public void Punch(Transform _target, float _power)
    {
        StartCoroutine(CoTween(0.25f, t => _target.localScale = Vector3.one * (1 + _power * Mathf.Sin(t * Mathf.PI))));
    }

    public IEnumerator CoFly(Sprite _sprite, Color _color, float _size, Vector3 _from, Vector3 _to)
    {
        Image image = Instantiate(imagePrefab, transform);
        image.sprite = _sprite;
        image.color = _color;
        image.rectTransform.sizeDelta = Vector2.one * _size;

        // 옆으로 휘어졌다가 목적지로 빨려 들어간다.
        Vector3 middle = Vector3.Lerp(_from, _to, 0.3f) + (Vector3)Random.insideUnitCircle * Screen.width * 0.15f;
        yield return CoTween(0.4f, t =>
        {
            t *= t;
            image.transform.position = Vector3.Lerp(Vector3.Lerp(_from, middle, t), Vector3.Lerp(middle, _to, t), t);
            image.transform.localScale = Vector3.one * (1 - t * 0.4f);
        });
        Destroy(image.gameObject);
    }

    public IEnumerator CoFlyGlow(Color _color, Vector3 _from, Vector3 _to)
    {
        return CoFly(glowSprite, _color, 60, _from, _to);
    }

    public void Burst(Color _color, int _count, Vector3 _position, float _scale = 1)
    {
        for (int i = 0; i < _count; i++)
        {
            Image image = Instantiate(imagePrefab, _position, Quaternion.identity, transform);
            image.sprite = glowSprite;
            image.rectTransform.sizeDelta = Vector2.one * Random.Range(30f, 70f) * _scale;
            Vector3 start = image.transform.localPosition;
            Vector3 direction = Quaternion.Euler(0, 0, Random.Range(0f, 360f)) * Vector3.right * Random.Range(150f, 450f) * _scale;
            StartCoroutine(CoTween(Random.Range(0.4f, 0.8f), t =>
            {
                image.transform.localPosition = start + direction * (1 - (1 - t) * (1 - t));
                image.color = new Color(_color.r, _color.g, _color.b, 1 - t);
            }));
            Destroy(image.gameObject, 0.9f);
        }
    }

    public void FloatText(string _message, Color _color, int _size, Vector3 _position)
    {
        Text text = Instantiate(textPrefab, _position, Quaternion.identity, transform);
        text.text = _message;
        text.fontSize = _size;
        Vector3 start = text.transform.localPosition;
        StartCoroutine(CoTween(0.9f, t =>
        {
            text.transform.localPosition = start + Vector3.up * 90 * t;
            text.transform.localScale = Vector3.one * (1 + 0.5f * Mathf.Max(0, 1 - t * 6));
            text.color = new Color(_color.r, _color.g, _color.b, Mathf.Min(1, 3 - t * 3));
        }));
        Destroy(text.gameObject, 1f);
    }

    public void Flash(Color _color, float _alpha)
    {
        StartCoroutine(CoTween(0.4f, t => flash.color = new Color(_color.r, _color.g, _color.b, _alpha * (1 - t))));
    }

    public void ShowJob(string _message, Vector3 _position)
    {
        Color gold = new Color(1, 0.8f, 0.35f);
        Flash(Color.white, 0.9f);
        ShowBanner(_message, gold, null, 3.5f);
        Burst(gold, 50, _position, 1.5f);
        Burst(Color.white, 30, _position, 1);
        CameraShake.Instance.Shake(0.6f);
    }

    // 화면이 어두워졌다가 무지개빛으로 터진다.
    public void ShowMyth(string _message, Sprite _icon, Vector3 _position, int _count)
    {
        StartCoroutine(CoMyth(_message, _icon, _position, _count));
    }

    // 신화 개수만큼 거듭 터진다.
    IEnumerator CoMyth(string _message, Sprite _icon, Vector3 _position, int _count)
    {
        yield return CoTween(0.5f, t => flash.color = new Color(0, 0, 0, 0.9f * t));
        ShowBanner(_message, Define.RarityColors[(int)Rarity.Myth], _icon, 2.5f + _count);
        for (int n = 1; n <= _count; n++)
        {
            for (int i = 0; i < 6; i++)
                Burst(Color.HSVToRGB(i / 6f, 0.6f, 1), 12, _position, 1.2f + 0.4f * n);
            CameraShake.Instance.Shake(0.5f + 0.3f * n);
            yield return CoTween(n < _count ? 0.8f : 1.5f, t =>
            {
                Color color = Color.HSVToRGB(Mathf.Repeat(t * 1.5f, 1), 0.5f, 1);
                color.a = 0.4f * (1 - t);
                flash.color = color;
            });
        }
    }

    public void ShowBanner(string _message, Color _color, Sprite _icon = null, float _duration = 1.5f)
    {
        bannerText.text = _message;
        bannerText.color = Color.Lerp(_color, Color.white, 0.4f);
        bannerLine.color = _color;
        bannerIcon.sprite = _icon;
        bannerIcon.gameObject.SetActive(_icon != null);
        // 문구 길이에 맞춰 글자 왼쪽에 붙인다.
        bannerIcon.rectTransform.anchoredPosition = Vector2.left * (bannerText.preferredWidth / 2 + 75);

        if (bannerRoutine != null)
            StopCoroutine(bannerRoutine);
        bannerRoutine = StartCoroutine(CoTween(_duration, t =>
        {
            banner.alpha = Mathf.Min(1, t * 10, (1 - t) * 5);
            banner.transform.localScale = new Vector3(1, Mathf.Min(1, t * 10), 1);
            bannerText.transform.localScale = Vector3.one * (1 + Mathf.Max(0, 1 - t * 6));
        }));
    }
}
