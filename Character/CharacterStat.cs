using UnityEngine;

public class CharacterStat
{
    public float MaxHP;
    public float AttackPower;
    public float Defense;
    public float CriticalChance;
    public float CriticalDamage;
    public float WalkSpeed;
    public float RunSpeed;
    public float RotateSpeed;
    public float DetectRange;

    public SkillData[] Skills;

    public CharacterStat(CharacterStatData data)
    {
        MaxHP = data.maxHP;
        AttackPower = data.attackPower;
        Defense = data.defense;
        CriticalChance = data.criticalChance;
        CriticalDamage = data.criticalDamage;
        WalkSpeed = data.walkSpeed;
        RunSpeed = data.runSpeed;
        RotateSpeed = data.rotateSpeed;
        DetectRange = data.detectRange;
        Skills = data.skills;
    }

    public SkillBase GetSkill(int index)
    {
        if (index >= 0 && index < Skills.Length)
            return Skills[index].skill;
        return null;
    }

    public ProjectileBase GetProjectileForSkill(int index)
    {
        if (index >= 0 && index < Skills.Length)
            return Skills[index].projectile;
        return null;
    }
}
