using System.Linq;
using UnityEngine;

public class Fireball : MonoBehaviour
{
    [SerializeField] float speed;
    // 폭발 그림의 반지름과 같은 값
    [SerializeField] float radius;
    [SerializeField] GameObject explosionPrefab;

    Monster target;
    Vector3 goal;

    public void Setup(Monster _target)
    {
        target = _target;
        goal = target.transform.position;
    }

    private void Update()
    {
        // 날아가는 동안 대상이 쓰러지면 있던 자리에서 터진다.
        if (target != null && !target.IsDead)
            goal = target.transform.position;
        else
            goal.x -= BattleController.Instance.ScrollSpeed * Time.deltaTime;

        Vector3 hit = goal + Vector3.up * 0.5f;
        transform.position = Vector3.MoveTowards(transform.position, hit, speed * Time.deltaTime);
        if (transform.position == hit)
            Explode();
    }

    void Explode()
    {
        Destroy(Instantiate(explosionPrefab, goal, Quaternion.identity), 1);
        CameraShake.Instance.Shake(0.08f);
        foreach (Monster monster in BattleController.Instance.Monsters.Where(monster => Vector2.Distance(monster.transform.position, goal) <= radius).ToArray())
            monster.TakeDamage(GameManager.Instance.WarriorAttack * Define.FireballRate, new Color(1, 0.6f, 0.2f));
        Destroy(gameObject);
    }

    // 개발 중 범위 확인용
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1, 0.5f, 0);
        Gizmos.DrawWireSphere(goal, radius);
    }
}
