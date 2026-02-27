using UnityEngine;

public class GroundBehavior : StatusEffectBehaviorBase
{
    // 침묵 상태를 유지한다 (기본 공격을 제외한 스킬 공격을 공격하지 못하게 리턴)
    // 우선 플레이어의 경우, 장비로 공격하므로 침묵을 받지 못함
    // 몬스터의 경우 AttackState에서 리턴해주어, 기본공격만 할 수 있게 한다.
    public GroundBehavior()
    { effect = StatusEffectDatabase.Instance.GetEffect(StatusEffectType.Ground); }

    public override void OnApply(CharacterBase character)
    {
        base.OnApply(character);
        character.isSilence = true;
    }

    public override void OnExpire(CharacterBase character)
    {
        base.OnExpire(character);
        character.isSilence = false;
    }

}
