using Mono.Cecil.Cil;
using System.Collections.Generic;
using UnityEngine;

public class StatusEffectComponent : MonoBehaviour
{
    private ActiveEffect currentEffect = null;
    private CharacterBase character;
    private StatusEffectGaugeSystem gaugeSystem = new();

    private float reactLockTime = 2f;
    private float reactTimer = 0f;

    private void Awake()
    {
        character = GetComponent<CharacterBase>();
    }

    private void Update()
    {
        if (currentEffect == null)
        {
            reactTimer += Time.deltaTime;
        }
        
        gaugeSystem.UpdateGauge(Time.deltaTime);

        if (currentEffect == null) return;

        currentEffect.timer += Time.deltaTime;
        currentEffect.tickTimer += Time.deltaTime;

        if (currentEffect.tickTimer >= currentEffect.effect.tickInterval)
        {
            currentEffect.tickTimer = 0f;
            currentEffect.effectBehavior.OnTick(character);
        }

        if (currentEffect.timer >= currentEffect.effect.duration)
        {
            ExpireCurrentEffect();
        }
    }

    public void ApplyStatusEffect(StatusEffect newEffect)
    {
        if (IsImmuneTo(newEffect.sourceElement)) return;

        if (currentEffect != null)
        {
            currentEffect.effectBehavior.OnExpire(character);
        }

        var behavior = StatusEffectBehaviorFactory.Create(newEffect.effectType);
        
        behavior?.OnApply(character);
        
        var newActiveEffect = new ActiveEffect
        {
            effect = newEffect,
            timer = 0f,
            tickTimer = 0f,
            effectBehavior = behavior
        };

        reactTimer = 0f;
    }

    private bool IsImmuneTo(ElementType element)
    {
        return character != null && 
            character.ElementWeaknessSystem?.IsImmuneTo(element) == true;
    }

    public void AddGauge(ElementType element)
    {
        if (IsImmuneTo(element)) return;

        if (currentEffect != null || reactTimer < reactLockTime) return;

        gaugeSystem.AddGauge(element, this);
    }

    public void TryReceiveElement(ElementType newElement)
    {
        if (!gaugeSystem.HasStatusEffect) return;

        ElementType current = currentEffect.effect.sourceElement;

        if (ElementalReactionSystem.TryReact(current, newElement,
            out var reactionEffectType))
        {
            var newEffect = StatusEffectDatabase.Instance.
                GetEffect(reactionEffectType);
            if (newEffect != null)
            {
                ApplyStatusEffect(newEffect);
                gaugeSystem.Clear();
            }
        }
    }

    public void ApplyElement(ElementType element)
    {
        TryReceiveElement(element);
        AddGauge(element);
    }

    public void ExpireCurrentEffect()
    {
        if (currentEffect == null) return;

        currentEffect.effectBehavior?.OnExpire(character);
        currentEffect = null;
        reactTimer = 0f;
    }

    [System.Serializable]
    private struct StatusEffectVFXBinding
    {
        public StatusEffectType effectType;
        public PoolObjectData poolData;
    }

    private class ActiveEffect
    {
        public StatusEffect effect;
        public float timer;
        public float tickTimer;
        public IStatusEffectBehavior effectBehavior;
    }
}
