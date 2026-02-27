using UnityEngine;

// bow, bomb에만 사용되는 기믹 인터페이스
public interface IWeaponGimmickBehavior
{
    WeaponGimmickKey WeaponGimmickKey { get; }

    void OnEquip(PlayerCharacter owner);
    void OnUse();
    void OnUnequip();
}

public enum WeaponGimmickKey
{
    Bow,               // 튜토리얼에서 획득 가능 : 대응 속성 (All)
    Bomb,              // 시작마을에서 획득 가능 : 대응 속성 (All)
}