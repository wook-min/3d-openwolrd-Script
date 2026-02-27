using UnityEngine;

public interface IMovableController
{
    // 움직임을 멈추는 함수
    public void StopMovement();

    // 다시 움직이는 함수
    public void ResumeMovement();


    // 간헐적으로 움직임이 마비되는 함수
    public void ParalysisMovement(float duration);


}
