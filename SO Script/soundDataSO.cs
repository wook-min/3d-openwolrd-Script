using UnityEngine;

/// <summary>
/// 사운드클립을 보유하고 있는 SO입니다. 
/// </summary>
[CreateAssetMenu(fileName = "soundDataSO", menuName = "Game Data/SoundDataSO")]
public class soundDataSO : ScriptableObject
{
    public string SOname;
    public SoundType type;
    public AudioClip clip;
    public bool loop = false;
}

/// <summary>
/// world : 설정창 열면 정지 되는 사운드, ui : 설정창을 열어도 계속되는 사운드
/// </summary>
public enum SoundType
{
    WORLD,                      // 필드 기본
    WORLD_PROJECTILE,           // 투사체
    WORLD_SKILL,                // 스킬
    WORLD_MONSTER,              // 몬스터
    WORLD_SFX,                  // 필드 내 캐릭터, 몬스터 대사
    WORLD_VOICE,                // 환경 sfx (폭발, 파괴음)
    World_BGM,                  // BGM(설정창에서도 멈추지 않게)
    UI,                         // ui 효과음
}
