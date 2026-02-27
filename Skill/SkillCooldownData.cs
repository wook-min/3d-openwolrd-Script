using UnityEngine;

public class SkillCooldownData
{
    public SkillBase skill;
    public float LastUsedTime;
    public float cooldown;
    public bool IsReady => Time.time >= LastUsedTime + skill.cooldown;

    public void MarkUsed()
    {
        LastUsedTime = Time.time;
    }
}
