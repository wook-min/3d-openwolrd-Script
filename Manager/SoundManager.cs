using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// 사운드 총괄 매니저. 볼륨 변경은 세팅 매니저를 통해.(이벤트로 발동함)
/// </summary>
public class SoundManager : SingletonBase<SoundManager>
{
    [SerializeField] private PoolObjectData audioSourcePrefab;
    //TODO: 사운드 SO 시리얼라이즈필드로 넣기. 여기서 관리하는 게 편해보임
    private Dictionary<string, soundDataSO> sounds = new();

    [SerializeField] private AudioMixer worldMixer;
    [SerializeField] private AudioMixer BGMMixer; // 정지 안되게 별도 믹서그룹으로
    [SerializeField] private AudioMixer UIMixer;

    public event Action<AudioSource> OnAudioStopped;

    // 총괄하는 볼륨
    public float masterVolume  {get; private set;}
    // bgm관련 볼륨
    public float bgmVolume     {get; private set;}
    // skill, monster, sfx, projectile, voice 설정 볼륨
    public float sfxVolume     { get; private set; }
    // ui 버튼, 클릭, 등등 볼륨
    public float UIVolume      { get; private set; }

    #region 생명 주기(Life Cycle)

    protected override void Awake()
    {
        base.Awake();

        var soundSO = Resources.LoadAll<soundDataSO>("SO/Sound");

        foreach (var sound in soundSO)
        {
            sounds.Add(sound.name, sound);
        }

    }

    private void OnEnable()
    {
        SettingsManager.Instance.OnMasterVolumeChanged -= SetMasterVolume;
        SettingsManager.Instance.OnBGMVolumeChanged -= SetBGMVolume;
        SettingsManager.Instance.OnSFXVolumeChanged -= SetSFXVolume;
        SettingsManager.Instance.OnUIVolumeChanged -= SetUIVolume;

        SettingsManager.Instance.OnMasterVolumeChanged += SetMasterVolume;
        SettingsManager.Instance.OnBGMVolumeChanged += SetBGMVolume;
        SettingsManager.Instance.OnSFXVolumeChanged += SetSFXVolume;
        SettingsManager.Instance.OnUIVolumeChanged += SetUIVolume;
    }

    private void OnDisable()
    {
        SettingsManager.Instance.OnMasterVolumeChanged -= SetMasterVolume;
        SettingsManager.Instance.OnBGMVolumeChanged -= SetBGMVolume;
        SettingsManager.Instance.OnSFXVolumeChanged -= SetSFXVolume;
        SettingsManager.Instance.OnUIVolumeChanged -= SetUIVolume;
    }

    #endregion

    // 플레이할 사운드SO 이름과 AudioSource가 붙을 위치만 정해주면 알아서 생성해서 재생하는 함수입니다.
    // AudioSource를 반환하여, Pause Manager에서 리스트로 보관했다가 현재 재생중인 사운드를 정지시킵니다.
    public AudioSource PlaySound(string name, Vector3 pos)
    {
        if (!sounds.ContainsKey(name))
        {
            DebugLogger.Warn($"[SoundManager] 존재하지 않는 sound 이름 {name}입니다.");
            return null;
        }

        var obj = PoolManager.Instance.Get(audioSourcePrefab);
        obj.transform.position = pos;

        var source = obj.GetComponent<AudioSource>();
        var output = source.outputAudioMixerGroup;

        if (sounds[name].type == SoundType.UI)
        {
            output = UIMixer.FindMatchingGroups("Master")[0];
        }
        else if (sounds[name].type == SoundType.World_BGM)
        {
            output = BGMMixer.FindMatchingGroups("Master")[0];
        }
        else
        {
            switch(sounds[name].type)
            {
                case SoundType.WORLD_PROJECTILE:
                    output = worldMixer.FindMatchingGroups("Master/Projectile")[0];
                        break;
                case SoundType.WORLD_SKILL:
                    output = worldMixer.FindMatchingGroups("Master/Skill")[0];
                    break;
                case SoundType.WORLD_MONSTER:
                    output = worldMixer.FindMatchingGroups("Master/Monster")[0];
                    break;
                case SoundType.WORLD_VOICE:
                    output = worldMixer.FindMatchingGroups("Master/Voice")[0];
                    break;
                case SoundType.WORLD_SFX:
                    output = worldMixer.FindMatchingGroups("Master/SFX")[0];
                    break;
            }
        }

        source.loop = sounds[name].loop;
        source.Play();
        StartCoroutine(WaitForClipEnd(source));
        return source;
    }

    #region 볼륨 조절

    // 세팅 매니저에서 로드 시 사용할 함수. 혹은 ui에서 일괄 변경용
    public void ApplyVolume(float mV, float bV, float sV, float uV)
    {
        masterVolume = mV;
        bgmVolume = bV;
        sfxVolume = sV;
        UIVolume = uV;

        SetMasterVolume(masterVolume);
        SetBGMVolume(bgmVolume);
        SetSFXVolume(sfxVolume);
        SetUIVolume(UIVolume);
    }

    public void SetMasterVolume(float volume)
    {
        masterVolume = volume;
        var masterDecibel = LinearToDecibel(masterVolume);
        var bgmDecibel = LinearToDecibel(bgmVolume);
        var uiDecibel = LinearToDecibel(UIVolume);

        worldMixer.SetFloat("World_Master", masterDecibel);
        BGMMixer.SetFloat("BGM", masterDecibel + bgmDecibel);
        UIMixer.SetFloat("UI", masterDecibel + uiDecibel);
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume = volume;
        var masterDecibel = LinearToDecibel(masterVolume);
        var bgmDecibel = LinearToDecibel(bgmVolume);

        BGMMixer.SetFloat("BGM", masterDecibel + bgmDecibel);
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = volume;
        var sfxDecibel = LinearToDecibel(sfxVolume);

        worldMixer.SetFloat("World_Skill", sfxDecibel);
        worldMixer.SetFloat("World_Projectile", sfxDecibel);
        worldMixer.SetFloat("World_Monster", sfxDecibel);
        worldMixer.SetFloat("World_Voice", sfxDecibel);
        worldMixer.SetFloat("World_SFX", sfxDecibel);
    }

    public void SetUIVolume(float volume)
    {
        UIVolume = volume;
        var masterDecibel = LinearToDecibel(masterVolume);
        var uiDecibel = LinearToDecibel(UIVolume);

        UIMixer.SetFloat("UI", masterDecibel + uiDecibel);
    }

    private float LinearToDecibel(float volume)
    {
        if (volume <= 0.0001f) return -80f;
        return Mathf.Log10(volume) * 20f;
    }

    #endregion

    // 음원 재생이 끝나면 알아서 풀로 리턴시키는 코루틴
    private IEnumerator WaitForClipEnd(AudioSource src)
    {
        if (src == null) yield break;

        while (src != null && src.gameObject.activeInHierarchy)
        {
            if (PauseManager.Instance.IsPaused)
            {
                yield return null;
                continue;
            }

            if (!src.isPlaying)
                break;

            yield return null;
        }
        
        if (src != null)
        {
            if (src.gameObject.transform.parent != null)
            {
                src.gameObject.transform.parent = null;
            }

            PoolManager.Instance.ReturnToPool(src.gameObject);
            OnAudioStopped?.Invoke(src);
        }
    }

    // 투사체 등에서 풀로 리턴할때 오디오를 멈추는 함수.(풀 리턴은 코루틴이 알아서 처리)
    public void StopSound(AudioSource src)
    {
        if (src == null) return;
        src.loop = false;
        src.transform.parent = null;
        src.Stop();
    }
}
