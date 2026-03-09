using UnityEngine;

public class PlayerAnimator : AnimatorComponent
{
    [Header("애니메이션 파라미터")]
    [SerializeField] string Horizontal = "Horizontal";
    [SerializeField] string Vertical = "Vertical";
    [SerializeField] string norMove = "norMove";
    [SerializeField] string IsMove = "IsMove";
    [SerializeField] string IsLockOn = "IsLockOn";

    PlayerComponent pchub;

    private void Awake()
    {
       if (hub is PlayerComponent pc)
        {
            pchub = pc;
        }
    }

    #region Locomotion 애니


    public void SetIsMove(bool value)
        => animator.SetBool(IsMove, value);

    public void SetIsLockOn(bool value)
        => animator.SetBool(IsLockOn, value);

    public void SetTurnRight()
        => animator.SetTrigger("TurnRight");

    public void SetTurnLeft()
    => animator.SetTrigger("TurnLeft");

    public void SetTurnBackR()
    => animator.SetTrigger("TurnBackR");

    public void SetTurnBackL()
        => animator.SetTrigger("TurnBackL");


    public void SetMoveBlend(float h, float v)
    {
        animator.SetFloat(Horizontal, h);
        animator.SetFloat(Vertical, v);
    }

    public void SetMoveBlend(float move)
    {
        animator.SetFloat(norMove, move);
    }


    #endregion

    #region Combat 애니

    public void PlayAttack()
    {
        
    }

    public void PlayHit()
    {
        
    }
    public void PlayDead()
    {
        
    }

    #endregion

}
