using UnityEngine;

// ThunderBoots 사용시 나타날 ThunderWave 프리팹에 붙일 컴포넌트입니다.
public class ThunderWave : MonoBehaviour, IPoolable
{
    public float maxRadius = 3f;
    public float growDuration = 0.5f;
    public float elaspedTime = 0f;

    private Vector3 originalScale;
    private SphereCollider triggerCollider;
    private float originalRadius;

    private CharacterBase player;

    public PoolObjectData poolData { get; }

    private void Awake()
    {
        triggerCollider = GetComponent<SphereCollider>();
    }

    private void Update()
    {
        elaspedTime += Time.deltaTime;
        float t = Mathf.Clamp01(elaspedTime / growDuration);
        float currentRadius = Mathf.Lerp(originalRadius, maxRadius, t);
        triggerCollider.radius = currentRadius;

        float scaleFactor = currentRadius / originalRadius;
        transform.localScale = originalScale * scaleFactor;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out CharacterBase character)) return;

        if (character == player) return; // 플레이어는 영향이 없음

        float stunTime = Random.Range(0.5f, 1f);
        character.ChangeFSMState(new StunState(character, stunTime));
        
        // 전기속성 게이지 공격
        character.ReceiveElement(ElementType.Electric);
    }

    public void Init(CharacterBase player)
    {
        this.player = player;
    }

    public void OnGetFromPool()
    {
        originalScale = transform.localScale;
        elaspedTime = 0f;
        originalRadius = triggerCollider.radius;
    }

    public void OnReturnToPool()
    {
        transform.localScale = originalScale;
        triggerCollider.radius = originalRadius;
    }
}
