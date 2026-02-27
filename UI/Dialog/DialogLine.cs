using UnityEngine;

/// <summary>
/// 한 줄의 대사 정보를 저장하는 클래스
/// JSON 파일에서 파싱되어 DialogUIManager에서 사용
/// </summary>
[System.Serializable]
public class DialogLine
{
    public string speakerName;          // 대사 화자 이름
    public string speakerColor;      // 이름 색상 (enum)
    public bool speakerPosition;        // 대사 화자 위치(0 : 왼쪽, 1 : 오른쪽)
    public string faceIndex;         // 얼굴 표정 종류
    [TextArea(2, 5)]                    
    public string text;                 // 실제 대사 텍스트
}
