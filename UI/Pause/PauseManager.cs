using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 전역을 정지시켜서 ui를 출력시키는 걸 관리하는 매니저
/// 이벤트 버스를 총괄해서 관리하며, 투사체, 적AI, 사운드 같은 것들을 등록하여 정지.
/// </summary>
public class PauseManager : SingletonBase<PauseManager>
{

    private Dictionary<GameObject, IPausable> pauseObjects = new();
    private List<AudioSource> playingAudioSources = new();

    public bool IsPaused { get; private set; } // 게임 정지 여부를 확인하는 값


    #region 생명주기
    protected override void Awake()
    {
        base.Awake();
    }

    private void OnEnable()
    {
        EventBus.PauseRequested -= HandlePauseRequest;
        EventBus.UnpauseRequested -= HandleUnpauseRequest;
        SoundManager.Instance.OnAudioStopped -= Unregister;

        EventBus.PauseRequested += HandlePauseRequest;
        EventBus.UnpauseRequested += HandleUnpauseRequest;
        SoundManager.Instance.OnAudioStopped += Unregister;
    }

    private void OnDisable()
    {
        EventBus.PauseRequested -= HandlePauseRequest;
        EventBus.UnpauseRequested -= HandleUnpauseRequest;
        SoundManager.Instance.OnAudioStopped -= Unregister;
    }
    #endregion

    // 인터페이스를 가진 객체를 참조시키게 등록 및 해제.
    public void Register(GameObject go, IPausable p)
    {
        if (!pauseObjects.ContainsKey(go))
        {
            pauseObjects.Add(go, p);
        }   
        else
        {
            DebugLogger.Warn($"[PauseManager] 이미 {go.name}을 딕셔너리가 보유 중입니다.");
            return;
        }
    }

    // 음원 재생 시 이곳에 등록
    public void Register(AudioSource source)
    {
        if (!playingAudioSources.Contains(source))
            playingAudioSources.Add(source);
    }

    // 풀링 파괴 시 호출
    public void Unregister(GameObject go)
    {
        if (pauseObjects.ContainsKey(go))
            pauseObjects.Remove(go);
    }
    // 이벤트 구독으로 음원 재생 종료 시 자동 해제
    public void Unregister(AudioSource source)
    {
        if (playingAudioSources.Contains(source))
            playingAudioSources.Remove(source);
    }

    public void SetPause(bool pause)
    {
        IsPaused = pause;

        foreach (var kvp in pauseObjects)
        {
            if (pause)
                kvp.Value.OnPause();
            else
                kvp.Value.OnResume();
        }

        for (int i = playingAudioSources.Count - 1; i >= 0; i--)
        {
            var sound = playingAudioSources[i];
            if (sound == null)
            {
                playingAudioSources.RemoveAt(i);
                continue;
            }

            if (pause)
                sound.Pause();
            else
                sound.UnPause();
        }

        Time.timeScale = pause ? 0 : 1;

    }

    public void HandlePauseRequest()
    {
        if (!IsPaused)
        {
            SetPause(true);
            EventBus.PublishPaused();
            DebugLogger.Log("[PauseManager] 게임 일시정지 완료");
        }
    }

    public void HandleUnpauseRequest()
    {
        if (IsPaused)
        {
            SetPause(false);
            EventBus.PublishResumed();
            DebugLogger.Log("[PauseManager] 게임 재개 처리 완료");
        }
    }

    
}
