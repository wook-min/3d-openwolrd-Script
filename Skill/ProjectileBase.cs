using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ProjectileBase : MonoBehaviour
{
    private EffectComponent activeEffect;
    protected CharacterBase caster;
    protected Vector3 direction;
    protected Vector3 startPos;

    // 참조 보관용. 가져오는 곳은 skillbase
    protected PoolObjectData projObjectData; 
    protected PoolObjectData skillEffectData; // 스킬 타격시 효과 이펙트 SO
    protected PoolObjectData skillSoundData; // 스킬 타격시 효과음 SO

    public float rangeRadius = 1f;
    public float damage;

    public event Action OnHit;
    public event Action OnComplete;

    public virtual float speed => 2f;
    public virtual float maxDistance => 10f;

    public SkillType skillType = SkillType.None;
    protected bool hasCollided = false;

    protected virtual void OnEnable()
    {
        startPos = transform.position; // 스킬에 따라 무기 끝이나, 정면에 어느정도 띄우는게 더 보기 좋을듯
        hasCollided = false;
    }

    public virtual void Init(CharacterBase caster, Vector3 target, SkillBase skillBase)
    {
        this.caster = caster;
        this.rangeRadius = skillBase.rangeRadius;
        startPos = caster.FirePoint.position;
        direction = (target - caster.FirePoint.position).normalized;
        projObjectData = skillBase.ProjObjectData;
        skillEffectData = skillBase.SkillEffectData;
        skillSoundData = skillBase.SkillSoundData;
    }

    protected virtual void Update()
    {
        if (!hasCollided)
        {
            transform.Translate(direction * speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, startPos) > maxDistance)
            {
                ReturnToPool();
            }
        }
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (hasCollided) return;

        hasCollided = true;
        OnHit?.Invoke();

        if (skillType == SkillType.None)
            ApplyNoneTargetDamage(other);
        else
        {
            ApplyAreaDamage(skillType);
        }

        if (skillSoundData != null)
        {
            GameObject soundGO = PoolManager.Instance.Get(skillSoundData);
            soundGO.transform.position = transform.position;

            var audio = soundGO.GetComponent<AutoAudioComponent>();
            if (audio != null)
            {
                audio.InitAudio(skillSoundData);
                audio.PlayAudio(); 
            }
        }

        if (skillEffectData != null)
        {
            var effect = PoolManager.Instance.Get(skillEffectData);
            effect.transform.position = transform.position;
            activeEffect = effect.GetComponent<EffectComponent>();

            if (activeEffect != null)
            {
                activeEffect.InitEffect(skillEffectData);
                activeEffect.OnEffectEnd += OnEffectFinished;
            }
            else
            {
                OnEffectFinished();
            }
        }
        else
        {
            OnEffectFinished();
        }
    }

    protected virtual void ApplyNoneTargetDamage(Collider other)
    {
        if (other.TryGetComponent<HealthComponent>(out var targetHealth))
        {
            float dmg = CalculateDamage(caster, targetHealth.GetCharacter());
            targetHealth.TakeDamage(dmg);
        }
    }

    protected virtual void ApplyAreaDamage(SkillType type)
    {
        if (type == SkillType.None) return;
        else
        {
            List<Collider> hitTargets = new();
            switch (type)
            {
                case SkillType.AreaCircle:
                    hitTargets.AddRange(Physics.OverlapSphere(transform.position, rangeRadius));
                    break;
                case SkillType.AreaCone:
                    {
                        Collider[] candidates = Physics.OverlapSphere(transform.position, rangeRadius);
                        float coneAngle = 45f;

                        foreach (var col in candidates)
                        {
                            Vector3 toTarget = (col.transform.position - transform.position).normalized;
                            float dot = Vector3.Dot(direction, toTarget);

                            if (dot >= Mathf.Cos(coneAngle * Mathf.Deg2Rad * 0.5f))
                            {
                                hitTargets.Add(col);
                            }
                        }
                    }
                    break;
                case SkillType.AreaRect:
                    Vector3 halfExtents = new Vector3(rangeRadius, rangeRadius, rangeRadius);
                    hitTargets.AddRange(Physics.OverlapBox(transform.position, halfExtents));
                    break;
                default:
                    hitTargets = null;
                    break;
            }

            foreach (var hit in hitTargets)
            {
                if (hit.TryGetComponent<HealthComponent>(out var targetHealth))
                {
                    float dmg = CalculateDamage(caster, targetHealth.GetCharacter());
                    targetHealth.TakeDamage(dmg);
                }
            }
        }
    }


    protected virtual float CalculateDamage(CharacterBase caster, CharacterBase target)
    {
        float att = caster.GetAttackPower();
        float def = target.GetDefense();
        float logFactor = Mathf.Log10(att / def) * 10f;
        float critMult = UnityEngine.Random.value <= caster.GetCriticalChance()
            ? caster.GetCriticalDamage() : 1f;
        float rng = UnityEngine.Random.Range(0.8f, 1.2f);

        return att * logFactor * critMult * rng;
    }

    protected virtual void ReturnToPool()
    {
        PoolManager.Instance.ReturnToPool(gameObject);
    }

    protected void OnEffectFinished()
    {
        if (activeEffect != null)
            activeEffect.OnEffectEnd -= OnEffectFinished;

        OnComplete?.Invoke();
        ReturnToPool();
    }
}
