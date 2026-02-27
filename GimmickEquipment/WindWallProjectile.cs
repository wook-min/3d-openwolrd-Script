using System.Collections;
using UnityEngine;

public class WindWallProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifeTime = 2f;

    private Rigidbody rb;
    private CharacterBase target;
    private Vector3 moveDir;
    private bool homing;

    private void Awake() => rb = GetComponent<Rigidbody>();

    // 적이 존재할때 Init
    public void Init(CharacterBase target)
    {
        this.target = target;
        homing = true;
        StartCoroutine(MoveRoutine());
    }

    // 적을 못찾았을때 단순 반사용
    public void Init(Vector3 direction)
    {
        moveDir = direction.normalized;
        homing = false;
        StartCoroutine(MoveRoutine());
    }

    private IEnumerator MoveRoutine()
    {
        float elapsed = 0f;
        while (elapsed < lifeTime)
        {
            if (homing)
            {
                if (target == null || !target.gameObject.activeInHierarchy)
                    break;

                Vector3 dir = (target.transform.position - transform.position).normalized;
                rb.linearVelocity = dir * speed;
            }
            else
            {
                rb.linearVelocity = moveDir * speed;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        PoolManager.Instance.ReturnToPool(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<CharacterBase>(out var character) && !character.IsPlayer)
        {
            DamageData damageData = new DamageData()
            {
                amount = 20f,
                element = ElementType.Wind,
                sourceType = DamageSourceType.StatusEffect
            };
            character.TakeDamage(character.CalculateDamage(damageData));
            character.ReceiveElement(ElementType.Wind);

            PoolManager.Instance.ReturnToPool(gameObject);
        }
    }
}
