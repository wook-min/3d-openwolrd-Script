using UnityEngine;

public class AutoAudioComponent : MonoBehaviour
{
    private AudioSource audioSource;
    private PoolObjectData origin;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void InitAudio(PoolObjectData poolData)
    {
        origin = poolData;
    }

    public void PlayAudio(float volume = 1f)
    {
        audioSource.volume = volume;
        audioSource.loop = false;
        audioSource.Play();

        Invoke(nameof(ReturnToPool), audioSource.clip.length + 0.1f);
    }

    private void ReturnToPool()
    {
        CancelInvoke();
        PoolManager.Instance.ReturnToPool(gameObject);
    }
}
