using UnityEngine;

public class MagicProjectile : MonoBehaviour
{
    [SerializeField] float speed;

    Monster target;

    public void Setup(Monster _target)
    {
        target = _target;
    }

    private void Update()
    {
        // 날아가는 동안 전사가 먼저 처치할 수 있다.
        if (target == null || target.IsDead)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 goal = target.transform.position + Vector3.up * 0.5f;
        transform.position = Vector3.MoveTowards(transform.position, goal, speed * Time.deltaTime);
        if (transform.position == goal)
        {
            target.TakeDamage(GameManager.Instance.WitchAttack, new Color(0.82f, 0.68f, 1));
            Destroy(gameObject);
        }
    }
}
