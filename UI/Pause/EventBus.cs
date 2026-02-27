using System;
using UnityEngine;

/// <summary>
/// 게임 정지, 재개 시에 관여하는 이벤트 버스 골자
/// </summary>
public class EventBus
{
    public static event Action PauseRequested;
    public static event Action UnpauseRequested;
    public static event Action Paused;
    public static event Action Resumed;

    public static void PublishPauseRequest() => PauseRequested?.Invoke();
    public static void PublishUnpauseRequest() => UnpauseRequested?.Invoke();
    public static void PublishPaused() => Paused?.Invoke();
    public static void PublishResumed() => Resumed?.Invoke();
}

/// <summary>
/// 정지 대상 공통 인터페이스(모든 움직이는 물체에 붙이기)
/// </summary>
public interface IPausable
{
    // 물리를 멈춰야할때는 Time.timeScale = 0; 
    // Update 기반 오브젝트는 enabled = false;
    void OnPause();
    void OnResume();
}
