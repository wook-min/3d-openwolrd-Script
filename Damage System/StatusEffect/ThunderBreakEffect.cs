using UnityEngine;

// 낙뢰, 틱마다 소환되며, 적 위에 떨어져 맞으면 데미지를 주고 풀로 리턴.
public class ThunderBreakEffect : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private string thunderSound = "ThunderSound";
    [SerializeField] private float fallSpeed = 20f;

    private BoxCollider triggerCollider;
    private GameObject thunder;
    private float timer = 0f;
    private float check = 5f;

    private void Awake()
    {
        triggerCollider = GetComponent<BoxCollider>();
        thunder = GetComponent<GameObject>();
        timer = 0f;
    }

    private void OnEnable()
    {
        timer = 0f;
    }

    private void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        timer += Time.deltaTime;
        if (timer >= check)
        {
            PoolManager.Instance.ReturnToPool(thunder);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<CharacterBase>(out var character)) return;

        character.TakeDamage(damage);
        SoundManager.Instance.PlaySound(thunderSound, character.transform.position);

        PoolManager.Instance.ReturnToPool(thunder);
    }
}
