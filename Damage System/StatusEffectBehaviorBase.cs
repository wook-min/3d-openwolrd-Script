using System;
using UnityEngine;

public class StatusEffectBehaviorBase : IStatusEffectBehavior
{
    protected GameObject vfxPrefab;
    protected GameObject effectPrefab;

    protected StatusEffect effect;

    public virtual void OnApply(CharacterBase character)
    {
        if (effect.vfxPrefab)
        {
            vfxPrefab = PoolManager.Instance.Get(effect.vfxPrefab);
            vfxPrefab.transform.position = character.transform.position;
            vfxPrefab.transform.SetParent(character.transform);
        }

        SoundManager.Instance.PlaySound(effect.sfxClip, character.transform.position);
    }

    public virtual void OnExpire(CharacterBase character) { }

    public virtual void OnTick(CharacterBase character)
    {
        if (vfxPrefab != null && vfxPrefab.activeSelf)
        {
            PoolManager.Instance.ReturnToPool(vfxPrefab);
        }
    }

    
}
