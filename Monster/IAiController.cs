using System;
using UnityEngine;

public interface IAiController
{
    // 행동 선택 (fsm 상태 enum)
    int DecideAction(MonsterBase monster, EnvironmentState env);

    // GA ai용 파라미터
    void UpdateParameters(float[] parameters);
}

public enum EnvironmentState
{

}
