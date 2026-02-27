using System.Collections;
using UnityEngine;

/// <summary>
/// 캐릭터 얼굴을 제어하는 스크립트 입니다. 내부에 enum으로 각 상태를 제어(int형)합니다
/// </summary>
public class FaceControl : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private string indexName = "FaceIndex";
    private FaceIndex currentFace = 0;

    public void SetAnimator(Animator animator)
    {
        this.animator = animator;
    }

    public void SetFace(FaceIndex newFace, float neutralTime = 0.2f)
    {
        if (newFace == currentFace) return;

        animator.SetInteger(indexName, (int)FaceIndex.NEUTRAL);

        StartCoroutine(SwitchAfterDelay(newFace, neutralTime));
    }

    private IEnumerator SwitchAfterDelay(FaceIndex faceIndex, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        animator.SetInteger(indexName, (int)faceIndex);
        currentFace = faceIndex;
    }
}
public enum FaceIndex
{
    NEUTRAL,    // 무표정
    FUN,        // 웃김
    SMILE,      // 미소
    JITO,       // 째려보는 눈
    DAMAGE,     // 상처받은 얼굴
    FAILED,     // 메롱하는 얼굴(혀 내밀고 난처한 표정)
    FIERCE,     // 입벌리고 놀란 표정
    SHARP,      //
    SURPRISED,  // 놀란 얼굴
    SAD         // 슬픈 얼굴
}


