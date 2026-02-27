using UnityEngine;

public interface IStatusEffectBehavior
{
    // 적용시에 사용
    void OnApply(CharacterBase character);

    // 틱당 상태이상 적용
    void OnTick(CharacterBase character);

    // 상태이상 해제 시에 적용
    void OnExpire(CharacterBase character);
}
