using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// WildFire 상태이상으로 생성되는 도트뎀을 유발하는 화염 장판입니다.
public class WildfireEffect : MonoBehaviour
{
    private float radius;
    private StatusEffect WFEffect;
    private SphereCollider triggerCollider;
    private float tickInterval;

    private Dictionary<CharacterBase, float> tickTimer = new(10);

    [field: SerializeField] public PoolObjectData poolData { get; }

    private void Awake()
    {
        WFEffect = StatusEffectDatabase.Instance.
            GetEffect(StatusEffectType.Wildfire);
        radius = 10f;
        triggerCollider = GetComponent<SphereCollider>();
        triggerCollider.radius = radius;

        tickInterval = WFEffect.tickInterval;
    }

    private void Update()
    {
        var keys = tickTimer.Keys.ToArray();
        foreach (var key in keys)
        {
            tickTimer[key] -= Time.deltaTime;
            if (tickTimer[key] <= 0f)
                tickTimer.Remove(key);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.TryGetComponent<CharacterBase>(out var character)) return;

        if (character.IsPlayer) return;

        if (tickTimer.ContainsKey(character)) return;

        var damage = CalculateStatusEffDamage.CalculateDamage
            (WFEffect, character);
        character.TakeDamage(damage);

        tickTimer[character] = tickInterval;
    }
}
