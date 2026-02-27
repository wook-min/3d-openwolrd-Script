using System;
using UnityEngine;

public class SkillBase : ScriptableObject
{
    public string SkillName;
    [SerializeField] private PoolObjectData projObjectData; // 투사체 SO
    [SerializeField] private PoolObjectData skillEffectData; // 스킬 타격시 효과 이펙트 SO
    [SerializeField] private PoolObjectData skillSoundData; // 스킬 타격시 효과음 SO

    public PoolObjectData ProjObjectData => projObjectData;
    public PoolObjectData SkillEffectData => skillEffectData;
    public PoolObjectData SkillSoundData => skillSoundData;

    public virtual float cooldown => 5f;
    public virtual float PowerMultiplier => 1f;
    public virtual float rangeRadius => 1f;
    public string aniTriggerName = "";
    // 개별 발사체에서 이름 설정 및 애니메이터 컨트롤러에서 파라미터로 미리 설정.
    public SkillType skillType;

    public virtual ProjectileBase Execute(CharacterBase caster, Vector3 target, Action onComplete)
    {
        var go = PoolManager.Instance.Get(projObjectData);
        if (go == null)
        {
            DebugLogger.Error($"[SkillBase] Failed to get projectile from pool : {projObjectData.name}");
            return null;
        }
        var projectile = go.GetComponent<ProjectileBase>();

        projectile.Init(caster, target, this);

        if (onComplete != null)
            projectile.OnComplete += onComplete;

        return projectile;
    }
}

public enum SkillType
{
    None,           // 단일 스킬
    AreaCircle,     // 원형 범위 스킬
    AreaCone,       // 방사형 범위 스킬
    AreaRect,       // 직사각형 범위 스킬
}
