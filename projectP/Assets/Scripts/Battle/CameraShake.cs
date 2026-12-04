using UnityEngine;

public class CameraShake : MonoBehaviour
{
    static CameraShake _instance = null;
    static public CameraShake Instance { get { return _instance; } }

    Vector3 origin;
    float power;

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        origin = transform.position;
    }

    private void Update()
    {
        power = Mathf.MoveTowards(power, 0, Time.deltaTime);
        transform.position = origin + (Vector3)Random.insideUnitCircle * power;
    }

    public void Shake(float _power)
    {
        power = Mathf.Max(power, _power);
    }
}
