using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

// WindSuit 사용 시 생성되는 바람벽입니다.
public class WindWall : MonoBehaviour
{
    // 지속시간 5초
    // 닿인 적, 투사체를 튕겨낸다 (적은 일정한 힘으로, 투사체는 튕겨내되 적이 있는 방향으로 유도되어)
    // 직접 닿인 적은 일정한 데미지와 함께 바람 속성 공격을 받는다.
    // 날아간 투사체는 바람 속성 공격을 한다.
    private CharacterBase player;
    // 반사 시 생성될 투사체 SO입니다.
    [SerializeField] private PoolObjectData windProj;

    private void Awake()
    {
        StartCoroutine(destory());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<CharacterBase>(out var character))
        {
            if (character == player) return;

            Vector3 direction = (transform.position - character.transform.position).normalized;
            float addForce = 2.0f;

            character.RB.AddForce(direction * addForce, ForceMode.Acceleration);

            character.ReceiveElement(ElementType.Wind);
            DamageData damageData = new DamageData()
            {
                amount = player.GetAttackPower(),
                element = ElementType.Wind,
                attacker = player,
                sourceType = DamageSourceType.StatusEffect,
                ignoreDefense = false
            };
            character.TakeDamage(character.CalculateDamage(damageData));
        }

        if (other.TryGetComponent<ProjectileBase>(out var projectile))
        {
            if (projectile.TryGetComponent<Rigidbody>(out var rb))
            {
                Vector3 incomingDirection = rb.linearVelocity.normalized;
                // closestPoint : 매개변수에서 가장 가까운 포인트를 반환함
                // 여기서는 windwall의 중심점(transform.position)에서 other의 가장 가까운점
                // 즉, 투사체가 맞은 부분을 반환해주는 것임
                Vector3 hitPoint = other.ClosestPoint(transform.position);

                PoolManager.Instance.ReturnToPool(projectile.gameObject);

                CharacterBase target = FindNearestEnemy(hitPoint, 8f);

                var windProjObj = PoolManager.Instance.Get(this.windProj);
                windProjObj.transform.position = hitPoint;

                if (windProjObj.TryGetComponent<WindWallProjectile>(out var windProj))
                {
                    if (target != null)
                    {
                        windProj.Init(target);
                    }
                    else
                    {
                        Vector3 normal = transform.forward;
                        Vector3 reflectDir = Vector3.Reflect(incomingDirection, normal);
                        windProj.Init(reflectDir);
                    }
                }
            }
        }
    }

    IEnumerator destory()
    {
        yield return new WaitForSeconds(5.0f);
        PoolManager.Instance.ReturnToPool(gameObject);
    }

    public void Init(CharacterBase player)
    {
        this.player = player;
    }

    private CharacterBase FindNearestEnemy(Vector3 startPosition, float radius)
    {
        Collider[] hits = Physics.OverlapSphere(startPosition, radius);
        float minDist = float.MaxValue;
        CharacterBase nearest = null;

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<CharacterBase>(out var enemy))
            {
                float dist = Vector3.Distance(startPosition, enemy.transform.position);
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = enemy;
                }
            }

        }

        return nearest;
    }
}
