using System.Collections.Generic;
using UnityEngine;

public class StatusEffectGaugeSystem
{
    private ElementType currentElement = ElementType.None;
    private float currentGauge = 0f;
    private float gaugeDecayTimer = 0f;

    // 게이지가 쌓이지 않을 때 감소되기 시작하는 시간
    [SerializeField] private float GaugeDecayDelay = 2f;
    // 초당 감소량
    [SerializeField] private float GaugeDecayRate = 0.5f;

    private bool hasActiveEffect = false;
    public bool HasStatusEffect => hasActiveEffect;
    public ElementType CurrentElement => currentElement;

    public void UpdateGauge(float deltaTime)
    {
        if (hasActiveEffect || currentElement == ElementType.None) return;

        gaugeDecayTimer += deltaTime;

        if (gaugeDecayTimer >= GaugeDecayDelay)
        {
            currentGauge = Mathf.Max(0f, currentGauge - GaugeDecayRate * deltaTime);
        }
    }

    // 게이지 누적 함수
    public void AddGauge(ElementType element, StatusEffectComponent component)
    {
        if (hasActiveEffect || element == ElementType.None) return;

        gaugeDecayTimer = 0f;

        if (currentElement != ElementType.None && currentElement != element)
        {
            currentGauge = 0f;
        }

        currentElement = element;

        StatusEffect effect = StatusEffectDatabase.Instance.GetByElement(element);
        if (effect == null) return;

        currentGauge += effect.GaugePerOnce;

        if (currentGauge >= effect.GaugeRequired)
        {
            currentGauge = 0f;
            hasActiveEffect = true;
            component.ApplyStatusEffect(effect);
        }
    }

    public void Clear()
    {
        currentGauge = 0f;
        currentElement = ElementType.None;
        hasActiveEffect = false;
        gaugeDecayTimer = 0f;
    }
}
