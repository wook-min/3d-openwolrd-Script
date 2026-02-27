using UnityEngine;

public interface IGimmickBehavior
{
    // FireAmulet, IceScuba, ThunderBoots, WindSuit, GroundDrill
    GimmickKey GimmickKey { get; }
    void OnEquip(PlayerCharacter owner);      // 장비시 호출
    float OnUse();                           // 사용시 호출 (마우스 클릭, 특정 키)
    void OnUnequip();                       // 장비 해제 시
}

public enum GimmickKey
{
    FireAmulet,        // 화염지대에서 획득 가능 : 대응 속성 (Fire)
    IceScuba,          // 빙하지대에서 획득 가능 : 대응 속성 (Ice)
    ThunderBoots,      // 전기지대에서 획득 가능 : 대응 속성 (Electric)
    WindSuit,          // 서풍지대에서 획득 가능 : 대응 속성 (Wind)
    GroundDrill,       // 사막지대에서 획득 가능 : 대응 속성 (Ground)
}
