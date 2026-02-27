using Unity.VisualScripting;
using UnityEngine;

public class BombProjectile : MonoBehaviour, IBallisticProjectile
{
    // ElementType 기준 0무속성 1불 2얼음 3전기 4바람 5땅
    
    private ProjectileProfile profile;
    private Rigidbody rb;
    private DamageData damageData;

    private Vector3 targetPos;
    private Vector3 launchVelocity;

    private float timer = 0f;

    private bool hasExploded = false;

    private AnimatorComponent animator;

    [Header("폭탄 세부 사항")]
    [SerializeField] private float explodeDelay = 3f;
    [SerializeField] private float explodeRadius = 3f;
    [SerializeField] private LayerMask damageLayer;
    [SerializeField] private ElementBombDataSO bombSO;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        launchVelocity = new Vector3(0, 0, 0);

        animator = GetComponent<AnimatorComponent>();
    }

    private void OnEnable()
    {
        timer = 0f;
        hasExploded = false;
        // animator.Play("IDLE", 0, 0f);
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= explodeDelay)
        {
            Explode();
            timer = 0f;
        }
    }

    public void Initialize(ElementBombDataSO data, CharacterBase attacker)
    {
        bombSO = data;

        damageData = new DamageData()
        {
            amount = data.damage,
            element = data.elementType,
            attacker = attacker,
            sourceType = DamageSourceType.Explosion,
            ignoreDefense = false
        };
    }

    // 간이로 만든 물성 초기화입니다. 물체가 흡사 중력의 영향을 받듯이 투사체 운동을 합니다.
    public void InitializeBallistics(Vector3 target, ProjectileProfile profile)
    {
        this.profile = profile;
        this.targetPos = target;
        timer = 0f;

        BallisticUtility.CalculateVelocity
            (transform.position, targetPos, 45f, out launchVelocity);
        rb.linearVelocity = launchVelocity;

        rb.useGravity = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mob") ||
            other.CompareTag("Boss") || other.CompareTag("Special_Structure"))
        {
            Explode();
        }
    }

    private void Explode()
    {
        if (hasExploded) return;

        hasExploded = true;

        if (bombSO.bombVFX != null)
        {
            var vfx = PoolManager.Instance.Get(bombSO.bombVFX);
            vfx.transform.SetParent(gameObject.transform);
            vfx.transform.position = transform.position;
            vfx.transform.rotation = Quaternion.identity;
        }
            
        SoundManager.Instance.PlaySound(bombSO.bombSound, gameObject.transform.position);

        Collider[] hits = Physics.OverlapSphere(transform.position, explodeRadius, damageLayer);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<IBombReactive>(out var reactive))
            {
                // 플레이어나 몹은 CharacterBase에서,
                // 보스몹은 bossBase에서,
                // 환경적 구조물은 StructureBase에서 관리함.
                reactive.OnBombHit(damageData);
            }
        }

        PoolManager.Instance.ReturnToPool(gameObject);
    }

    // 메카님 이벤트용 함수입니다. 애니메이션 종료 시 터지게 만듭니다.
    public void ExpoldedByAnimEvent()
    {
        Explode();
    }
}
