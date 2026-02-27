using UnityEngine;
using System.Collections.Generic;
using System;

public class SkillComponent : MonoBehaviour
{
    public List<SkillBase> skills = new List<SkillBase>();
    Dictionary<SkillBase, SkillCooldownData> cooldonws = new();
    CharacterBase owner;

    private Action onSkillComplete;

    private void Awake()
    {
        owner = GetComponent<CharacterBase>();
    }

    public void TryUseSkill(int index, Vector3 target, Action onComplete = null)
    {
        if (index < 0 || index >= skills.Count) return;

        var skill = skills[index];

        if (!cooldonws.TryGetValue(skill, out var cooldownData))
        {
            cooldownData = new SkillCooldownData { skill = skill };
            cooldonws.Add(skill, cooldownData);
        }

        if (!cooldownData.IsReady)
        {
            DebugLogger.Log($"{skill.SkillName} is still on cooldown");
            return;
        }

        onSkillComplete = onComplete;

        // owner.Animator.SetTrigger(skill.aniTriggerName);
        skill.Execute(owner, target, OnSkillFinished);

        cooldownData.MarkUsed();
    }

    private void OnSkillFinished()
    {
        DebugLogger.Log("Skill Finished.");

        onSkillComplete?.Invoke();
        onSkillComplete = null;

        owner.OnSkillFinished();
    }
}
