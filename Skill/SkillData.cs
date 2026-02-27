using UnityEngine;

public class SkillData
{
    public SkillBase skill;
    public ProjectileBase projectile;
    public float cooldown => skill.cooldown;
    public float Range => projectile.maxDistance;
    
    public SkillData(SkillBase skill, ProjectileBase projectile)
    {
        this.skill = skill;
        this.projectile = projectile;
    }
}
