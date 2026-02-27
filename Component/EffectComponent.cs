using System;
using Unity.VisualScripting;
using UnityEngine;

public class EffectComponent : MonoBehaviour
{
    public ParticleSystem particle;
    public event Action OnEffectEnd;
    public bool hasEnded = false;

    private PoolObjectData originData;

    public void InitEffect(PoolObjectData poolData)
    {
        hasEnded = false;
        originData = poolData;
    }

    private void Update()
    {
        if (!hasEnded && particle != null)
        {
            if (!particle.IsAlive(true))
            {
                EndEffect();
            }
        }
    }

    public void OnEffectEndByAnimation()
    {
        if (!hasEnded)
            EndEffect();
    }

    private void EndEffect()
    {
        hasEnded = true;
        OnEffectEnd?.Invoke();

        if (originData != null)
        {
            PoolManager.Instance.ReturnToPool(gameObject);
        }
        else
        {
            DebugLogger.Warn($"[EffectComponent] {gameObject.name} has no Pooldata");
        }
    }
}
