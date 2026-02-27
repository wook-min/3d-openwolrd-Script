using UnityEngine;

public class StatusEffectReference : MonoBehaviour
{
    [SerializeField] private StatusEffect effect;

    public StatusEffect GetEffect() => effect;
}
