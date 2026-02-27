using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

[CreateAssetMenu(fileName = "NewStatusEffect", menuName = "StatusEffect/StatusEffectData")]
public class StatusEffect : ScriptableObject
{
    public StatusEffectType effectType; // 상태이상 종류
    public float duration;      // 지속 시간
    public float tickInterval;  // 도트뎀 간격
    public float damagePerTick; // 틱당 데미지
    public float GaugeRequired; // 게이지형에서만 사용
    public float GaugePerOnce; // 공격 한번당 쌓이는 게이지양.
    public ElementType sourceElement; // 속성 출처



    [Header("비쥬얼 & 오디오 이펙트")]
    public PoolObjectData vfxPrefab; // 상태이상 발생 시 생성될 VFX 프리팹
    public string sfxClip;    // 효과음
    public PoolObjectData effectPrefab; // 상태이상 발생 시 추가로 생성되는 상위 상태이상 프리팹
}
