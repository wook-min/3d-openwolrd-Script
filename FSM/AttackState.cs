using System.Linq;
using UnityEngine;

public class AttackState : FSMState
{
    private CharacterStat stat;

    public AttackState(CharacterBase owner) : base(owner)
    {
        this.stat = owner.RuntimeStat;
        owner.fsmManager.SetFSMState(this);
    }

    public override void OnUpdate()
    {
        if (owner.isParalyzed)
        {
            owner.ChangeFSMState(new FlinchState(owner));
            return;
        }

        for (int i = 0; i < stat.Skills.Count(); i++)
        {
            if (Vector3.Distance(owner.transform.position, player.transform.position)
                < owner.GetSkillDistance(i))
            {
                if (owner.isSilence && i > 0)
                {
                    DebugLogger.Log($"{owner.name} is Silence!" +
                        $"skill[{i}] doesn't use");
                    continue;
                }
                    

                owner.UseSkill(i, player.transform.position, () =>
                {
                    owner.ChangeFSMState(new ChaseState(owner));
                });

                break;
            }
            
        }

        owner.ChangeFSMState(new ChaseState(owner));
    }


}
