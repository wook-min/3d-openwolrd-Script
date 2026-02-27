using UnityEngine;

/// <summary>
/// 기초 몬스터 데이터베이스
/// </summary>
public class MonsterData
{
    [Header("기본 정보")]
    public string monsterId;
    public string displayName; // 로컬라이징이 있으므로 추후 변경
    public Sprite icon;

    [Header("기본 스탯 템플릿")]
    public CharacterStatData baseStatData;

    [Header("레벨 배율")]
    public float hpMultiplier = 1f;
    public float attackMultiplier = 1f;
    public float defenseMultiplier = 1f;

    [Header("AI 허용 행동")]
    public ActionID[] allowedActions;

    [Header("속성 / 타입")]
    public ElementType elementType;

    /*[Header("드롭 정보")]
        // TODO: 드롭 테이블 생성
     */
}

