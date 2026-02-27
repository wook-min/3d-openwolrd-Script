using System;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class WorldTimeManager : SingletonBase<WorldTimeManager>
{

    public int currentDay { get; private set; } = 1;
    public TimeSegment currentSegment { get; private set; }

    public event Action OnTimeLoopReset;
    public int currentLoopID { get; private set; } = 0;

    protected override void Awake()
    {
        base.Awake();
        InitTimeState();
    }

    public void ProgressTime()
    {
        currentSegment++;
        if((int)currentSegment > 3)
        {
            currentSegment = TimeSegment.Morning;
            // 시간대가 변하는 연출도 추후에 넣으면 좋을듯?
            // 씬 변경은 x, 씬에는 다 넣어놓고, 시간대별로 setActive 형식으로.
            currentDay++;
        }

        if(currentDay > 5)
        {
            //TriggerFinalBossAwakening();
            // 최종 보스 부활 이벤트. 스토리 컷씬이 길게 이어지고,
            // 일정 분기를 지정해 스토리 진도에 따라, 그리고 되돌아간 횟수에 따라
            // 컷씬이 달라지게 설정.
        }
    }

    public void ResetTimeLoop()
    {
        currentDay = 1;
        currentSegment = TimeSegment.Morning;
        currentLoopID++;
        OnTimeLoopReset?.Invoke();
        // 클리어하지 않은 던전 리셋.
        // 다 잡았던 필드 몬스터 리셋.
        // 단, 마을은 진행도를 보존하되, 컷씬으로 설명
        // 인벤토리 보존, 장비 업그레이드 상태, 레벨 상태 보존.
        // 클리어한 던전은 다시 클리어하지 못하게 폐쇄된 상태로 보존.
    }

    public void LoadTimeState(int savedDay, TimeSegment savedSegment, int savedLoopID)
    {
        currentDay = savedDay;
        currentSegment = savedSegment;
        currentLoopID = savedLoopID;
    }

    private void InitTimeState()
    {
        currentDay = 1;
        currentSegment = TimeSegment.Morning;
    }

    
}

public enum TimeSegment
{ Morning, Noon, Evening, Night}
