using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// 블리자드가 만드는 서리 회오리 프리팹에 붙일 컴포넌트입니다.
public class BlizardEffect : MonoBehaviour, IPoolable
{
    public float maxRadius = 3f;
    public float growDuration = 5f;
    public float elapsedTime = 0f;

    private SphereCollider triggerCollider;
    private Vector3 originalScale;
    private Rigidbody rb;
    private float tickInterval;
    private StatusEffect blizardEff;

    private Dictionary<CharacterBase, float> tickTimers = new(10);
    private Dictionary<CharacterBase, float> BackupSpeed = new(10);


    [field: SerializeField] public PoolObjectData poolData { get; }

    private void Awake()
    {
        triggerCollider = GetComponent<SphereCollider>();
        rb = GetComponent<Rigidbody>();
        triggerCollider.isTrigger = true;
        rb.isKinematic = true; // 회오리의 움직임은 직접 제어하기 때문

        originalScale = transform.localScale;
        blizardEff = StatusEffectDatabase.Instance.GetEffect
            (StatusEffectType.Blizzard);

        tickInterval = blizardEff.tickInterval;

    }

    private void OnEnable()
    {
        triggerCollider.radius = 0.1f;
        elapsedTime = 0f;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;
        float t = Mathf.Clamp01(elapsedTime / growDuration);
        float currentRadius = Mathf.Lerp(0.1f, maxRadius, t);
        triggerCollider.radius = currentRadius;

        float scaleFactor = currentRadius / maxRadius;

        transform.localScale = originalScale * scaleFactor;

        var keys = tickTimers.Keys.ToArray();
        foreach (var key in keys)
        {
            tickTimers[key] -= Time.deltaTime;
            if (tickTimers[key] <= 0f)
            {
                tickTimers.Remove(key);
            }
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out CharacterBase character)) return;

        if (!BackupSpeed.ContainsKey(character))
        {
            float currentSpeed = character.Animator.Raw.speed;  
            BackupSpeed[character] = currentSpeed;
            character.Animator.Raw.speed = (currentSpeed * 0.75f);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.TryGetComponent(out CharacterBase character)) return;

        if (tickTimers.ContainsKey(character)) return;

        Vector3 direction = (character.transform.position - transform.position).normalized;
        float knockbackPower = 3f;

        character.RB.AddForce(direction * knockbackPower, ForceMode.Acceleration);

        if (!character.IsPlayer)
        {
            float damage = CalculateStatusEffDamage.CalculateDamage
                (blizardEff, character);
            character.TakeDamage(damage);
        }

        tickTimers[character] = tickInterval;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent(out CharacterBase character)) return;

        if (BackupSpeed.TryGetValue(character, out float originalSpeed))
        {
            character.Animator.Raw.speed = (originalSpeed);
            BackupSpeed.Remove(character);
        }
    }

    public void OnGetFromPool()
    {
        elapsedTime = 0f;
        triggerCollider.radius = 0.1f;
        transform.localScale = originalScale * 0.1f;
    }

    public void OnReturnToPool()
    {
        triggerCollider.radius = 0.1f;
        transform.localScale = originalScale;
    }

}
