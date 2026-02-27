using System.Collections;
using UnityEngine;

public class IceScubaShield : MonoBehaviour
{
    private CharacterBase player;
    private AnimatorComponent animator;
    private string animationName1 = "IceShieldActive";
    private string animationName2 = "IceShieldFinish";

    private void Awake()
    {
        animator = GetComponent<AnimatorComponent>();
    }

    public void Init(CharacterBase player)
    {
        this.player = player;
    }

    private void OnEnable()
    {
        player.SetInvincible(true);
        // animator.Play(animationName1);

        StartCoroutine(AutoFinishShield());
    }

    private void OnTriggerEnter(Collider other)
    {
        // animator.Play(animationName2);

        if (other.TryGetComponent<CharacterBase>(out var character))
        {
            character.TakeDamage(10f);
            character.ReceiveElement(ElementType.Ice);
        }

        player.SetInvincible(false);
        StartCoroutine(ReturnAfterDelay(0.5f));
    }

    void finishShield()
    {
        // animator.Play(animationName2);
        player.SetInvincible(false);
        StartCoroutine(ReturnAfterDelay(0.5f));
    }

    IEnumerator AutoFinishShield()
    {
        yield return new WaitForSeconds(5f);
        finishShield();
    }

    private IEnumerator ReturnAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        PoolManager.Instance.ReturnToPool(gameObject);
    }
}
