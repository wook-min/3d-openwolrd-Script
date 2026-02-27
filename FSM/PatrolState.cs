using UnityEngine;

public class PatrolState : FSMState
{
    private Vector3 targetPos;
    private float patrolSpeed = 1f;
    private float WaitTimer;
    private float waitTime = 2f;


    public PatrolState(CharacterBase owner) : base(owner)
    {
        owner.fsmManager.SetFSMState(this);
    }

    public override void OnEnter()
    {
        PickNewTarget();
    }

    public override void OnUpdate()
    {
        if (Vector3.Distance(owner.transform.position, player.transform.position) 
            < owner.GetDetectRange())
        {
            owner.ChangeFSMState(new ChaseState(owner));
        }


        if (Vector3.Distance(owner.transform.position, targetPos) > 0.1f)
        {
            WaitTimer = 0f;
            owner.transform.LookAt(targetPos);
            owner.transform.position = Vector3.MoveTowards(owner.transform.position,
                targetPos, patrolSpeed * Time.deltaTime);
           // owner.Animator?.SetInteger("Mechnim", 1); // 객체마다 맞춰서 오버라이드 할것.
        }
        else
        {
            // owner.Animator?.SetInteger("Mechnim", 0);
            WaitTimer += Time.deltaTime;
            if (WaitTimer >= waitTime)
            {
                PickNewTarget();
                WaitTimer = 0f;
            }
        }
        
    }

    void PickNewTarget()
    {
        Vector3Int myMap = owner.currentMapPosition;
        Vector3 center = MapManager.Instance.GetMapCenter(myMap);
        float range = MapManager.Instance.MapSize.x * 0.5f;

        Vector3 candidate;
        do
        {
            candidate = center + new Vector3(Random.Range(-range, range), 0, Random.Range(-range, range));
        }
        while (Vector3.Distance(owner.transform.position, candidate) < 8f); // 최소 거리 제한

        targetPos = candidate;
    }
}
