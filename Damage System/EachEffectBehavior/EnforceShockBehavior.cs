using UnityEngine;

// 번개 + 얼음 (마비 해제 + 적이면 넉백 + 피해)
public class EnforceShockBehavior : StatusEffectBehaviorBase
{
    private CharacterBase player;
    private float pushForce = 5f;

    public EnforceShockBehavior()
    {
        effect = StatusEffectDatabase.Instance.
            GetEffect(StatusEffectType.EnforceShock);
    }

    public override void OnApply(CharacterBase character)
    {
        if (character.IsPlayer) return;

        base.OnApply(character);
        player = character.fsmManager.player;
    }

    public override void OnTick(CharacterBase character)
    {
        if (character.IsPlayer) return;

        base.OnTick(character);

        if (player != null)
        {
            Vector3 direction =
            (player.transform.position - character.transform.position).normalized;

            if (character.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.AddForce(direction * pushForce);
            }
        }

        var damage = CalculateStatusEffDamage.CalculateDamage(effect, character);
        character.TakeDamage(damage);
    }


    public override void OnExpire(CharacterBase character)
    {
        if (character.IsPlayer) return;

        base.OnExpire(character);
    }
}
