using UnityEngine;

public enum StatusEffectType
{            
    // 기본 상태이상
    Burn,                     // 화상상태
    Freeze,                   // 빙결상태
    Shock,                    // 감전상태
    Wind,                     // 풍화상태
    Ground,                   // 땅 둔화 상태
                              // 

    // 여기부턴 복합적으로 작용하는 상위 상태이상 입니다.
    EnforceBurn,              // 불 + 땅 (도트 해제 + 적이면 순간적인 결산 딜)
    Wildfire,                 // 불 + 바람 (화상 강화 : 도트뎀 확산 + 지속시간 증가)

    EnforceFreeze,            // 얼음 + 불 (빙결 해제 + 적이면 순간적인 결산 딜)
    FrostExplosion,           // 얼음 + 땅 (동결 강화 + 도트뎀 증가 + 지속시간 증가)

    EnforceShock,             // 번개 + 얼음 (마비 해제 + 적이면 넉백 + 피해)
    ThunderBreak,             // 번개 + 불 (트루뎀 강화 + 하늘에서 낙뢰)
                              
    EnforceWind,      // 바람 + 전기 (얽힘 해제 + 적이면 주변 감전 데미지)
    Blizzard,                 // 바람 + 얼음 (넉백 + 서리 도트뎀)

    EnforceGround,              // 땅 + 바람 (둔화 해제 + 적이면 결산 딜)
    Petrification,            // 땅 + 전기 (대상 석화 + 풀릴 때 파열 데미지)

    None,
}
