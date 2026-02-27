using UnityEngine;

public class BlizzardBehavior : StatusEffectBehaviorBase
{
    // 바람 + 얼음 (넉백 + 서리 도트뎀) >> 딜 120
    // 서리 도트뎀의 경우 새로운 회오리를 캐릭터 주위로 생성하며,
    // 물리적 충돌은 없지만 트리거로 틱인터벌마다 도트딜을 넣습니다.
    // (아마 effectComponent쪽에서 구현하는게 맞을지도?)
    // 또한 서리 회오리는 틱마다 점점 커지며, 최대 반경 3미터가 됩니다.
    // (이에 맞춰 상태이상에 걸린 객체 또한 3미터까지 밀려납니다.(이미 구현함))

    private float originalSpeed;

    public BlizzardBehavior() 
    { effect = StatusEffectDatabase.Instance.GetEffect(StatusEffectType.Blizzard); }

    public override void OnApply(CharacterBase character)
    {
        base.OnApply(character);

        if (character.IsPlayer)
        {
            // 상위 상태이상 무효 + 다시 기존 상태로
            character.TryGetComponent<StatusEffectComponent>(out var Statuseff);
            Statuseff.ExpireCurrentEffect();
            return;
        }

        if (character.Animator != null)
        {
            originalSpeed = character.Animator.Raw.speed;
            character.Animator.Raw.speed = (originalSpeed * 0.75f);
        }
            

        if (effect.effectPrefab)
        {
            effectPrefab = PoolManager.Instance.Get(effect.effectPrefab);
            effectPrefab.transform.position = character.transform.position;
        }
    
    }

    public override void OnTick(CharacterBase character)
    {
        if (character == character.fsmManager.player)
        {
            // 상위 상태이상 무효 + 다시 기존 상태로
            return;
        }

        float damage = CalculateStatusEffDamage.CalculateDamage
            (StatusInfo.Blizzard, character);
        character.TakeDamage(damage);
    }

    public override void OnExpire(CharacterBase character)
    {
        base.OnExpire(character);

        if (character == character.fsmManager.player)
        {
            // 상위 상태이상 무효 + 다시 기존 상태로
            return;
        }

        if (character.Animator != null)
            character.Animator.Raw.speed = (originalSpeed);

        if (effectPrefab.activeSelf)
        {
            PoolManager.Instance.ReturnToPool(effectPrefab);
        }
    }
}
