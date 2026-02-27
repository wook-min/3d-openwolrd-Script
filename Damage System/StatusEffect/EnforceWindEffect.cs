using System.Collections.Generic;
using UnityEngine;

// EnforceWind에서 소환될 effectPrefab
// 점차 커져나가며, 영역 안의 적들에게 딜을 주고, 짧은 시간내에 사라짐.
public class EnforceWindEffect : MonoBehaviour, IPoolable
{
    [field: SerializeField] public PoolObjectData poolData { get; }
    private SphereCollider triggerCollider;
    private StatusEffect effect;
    private HashSet<CharacterBase> damagedCharacters
        = new(10);

    private float originalRadius;
    private float startRadius;
    private float maxRadius;

    private float timer;
    private float EndTime = 2f;
    private float increaseTime = 0.5f;
    private float elapsedTime = 0f;

    

    public void OnGetFromPool()
    {
        timer = 0f;
        elapsedTime = 0f;
        triggerCollider.radius = startRadius;
    }

    public void OnReturnToPool()
    {
        triggerCollider.radius = originalRadius;
        damagedCharacters.Clear();
    }

    private void Awake()
    {
        startRadius = 0.1f;
        maxRadius = 3f;

        timer = 0f;
        increaseTime = 0.5f;
        EndTime = 2f;
        elapsedTime = 0f;

        triggerCollider = GetComponent<SphereCollider>();
        originalRadius = triggerCollider.radius;
        triggerCollider.radius = startRadius;

        effect = StatusEffectDatabase.Instance.
            GetEffect(StatusEffectType.EnforceWind);
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;
        timer += Time.deltaTime;

        triggerCollider.radius = Mathf.Lerp(startRadius, maxRadius
            , elapsedTime / increaseTime);

        if (timer >= EndTime)
        {
            PoolManager.Instance.ReturnToPool(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<CharacterBase>(out var character)) return;
        if (damagedCharacters.Contains(character)) return;

        damagedCharacters.Add(character);

        var damage = CalculateStatusEffDamage.CalculateDamage
            (effect, character);
        character.TakeDamage(damage);
    }
}
