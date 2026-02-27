using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// DialogUI 통합 관리 매니저입니다.
/// </summary>
public class DialogUIManager : SingletonBase<DialogUIManager>
{
    // 구조
    // 1. 대사에 맞춰 PortraitGenerator로 프리팹 2개를 만든다.
    // 2. 대화에 맞춰 말하는 쪽 초상화에 강조 효과, 상황에 맞춰 표정도 변화
    // 3. 말하는 쪽에 맞춰 이름도 변화
    // 4. 타임라인 용 하나의 대사 타임라인 종료 알림 함수


    [Header("대사창 관련")]
    [SerializeField] private TypewriterEffect typewriterEffect;
    [SerializeField] private TMP_Text nameText;

    [Header("초상화 관련")]
    [SerializeField] private PortraitGenarator portraitGenarator;
    [SerializeField] private FaceControl LeftFaceControl;
    [SerializeField] private FaceControl RightFaceControl;

    // 히스토리 보기 용
    private int currentLine;
    private DialogLine currentDialog;


    #region 캐릭터 컬러 관련 딕셔너리
    private Dictionary<NameColor, Color> nameColorTable = new()
{
    {NameColor.MAIN, new Color(0.54f, 0.81f, 0.94f)},
    {NameColor.SUB, new Color(0.96f, 0.66f, 0.72f)},
    {NameColor.NPC1, new Color(0.66f, 0.90f, 0.64f)},
    {NameColor.NPC2, new Color(0.75f, 0.75f, 0.75f)},
    {NameColor.NPC3, new Color(1f, 1f, 1f)},
    {NameColor.ENEMY1, new Color(1f, 0.5f, 0.5f)},
    {NameColor.ENEMY2, new Color(1f, 0.25f, 0.25f)},
    {NameColor.ENEMY3, new Color(1f, 0.65f, 0f)},
    {NameColor.BOSS1, new Color(1f, 0.3f, 0.3f)},
    {NameColor.BOSS2, new Color(0.9f, 0.72f, 0f)},
    {NameColor.BOSS3, new Color(0.5f, 0.87f, 1f)},
    {NameColor.BOSS4, new Color(1f, 0.44f, 0.26f)},
    {NameColor.FINALBOSS, new Color(0.72f, 0.31f, 1f)},
};

    #endregion

    public void LoadDialog(string fileName)
    {
        TextAsset json = Resources.Load<TextAsset>($"Dialog/{fileName}");
        if (json == null)
        {
            DebugLogger.Error($"Dialog 파일을 찾을 수 없습니다: {fileName}");
            return;
        }

        DialogData data = JsonUtility.FromJson<DialogData>(json.text);
        currentLine = 0;

        if (!Enum.TryParse(data.leftCharacter, true, out PortraitEnum leftEnum))
        {
            DebugLogger.Error($"[Dialog Error] 잘못된 초상화명 : {data.leftCharacter}");
            return;
        }

        if (!Enum.TryParse(data.rightCharacter, true, out PortraitEnum rightEnum))
        {
            DebugLogger.Error($"[Dialog Error] 잘못된 초상화명 : {data.rightCharacter}");
            return;
        }

        portraitGenarator.ChangePortraitLeft(leftEnum);
        portraitGenarator.ChangePortraitRight(rightEnum);
        StartCoroutine(PlayDialog(data));
    }

    private IEnumerator PlayDialog(DialogData data)
    {
        foreach (var line in data.lines)
        {
            yield return null;
            while (Input.anyKeyDown)
                yield return null;

            nameText.text = line.speakerName;

            if (!Enum.TryParse(line.speakerColor, true, out NameColor nameColor))
            {
                DebugLogger.Error($"[Dialog Error] 잘못된 이름 색깔명 : {line.speakerColor}");
                yield break;
            }

            if (!Enum.TryParse(line.faceIndex, true, out FaceIndex faceIndex))
            {
                DebugLogger.Error($"[Dialog Error] 잘못된 얼굴 메카님명 : {line.faceIndex}");
                yield break;
            }

            nameText.color = nameColorTable[nameColor];
            if (line.speakerPosition)
            {
                LeftFaceControl.SetFace(faceIndex);
            }
            else
            {
                RightFaceControl.SetFace(faceIndex);
            }

            typewriterEffect.StartTyping(line.text);

            // 텍스트 타이핑 끝날 때까지 대기
            yield return new WaitUntil(() =>
            {
                if (Input.anyKeyDown) typewriterEffect.Skip();
                return !typewriterEffect.IsTyping;
            });

            yield return null; // 1프레임 기다리기
            while (Input.anyKeyDown)
                yield return null;

            // 플레이어 입력 대기
            yield return new WaitUntil(() => Input.anyKeyDown);
        }

        DebugLogger.Log("대화 종료");
    }

    public void OnClickSkip()
    {
        typewriterEffect.Skip();
    }
    
}

// 캐릭터에 따라 이름 텍스트 색깔이 바뀌는 이넘입니다.
public enum NameColor
{
    MAIN,           // 주인공
    SUB,            // 조연
    NPC1,           // npc1(명랑, 긍정)
    NPC2,           // npc2(시니컬, 허무)
    NPC3,           // npc3(평범)
    ENEMY1,         // 잡몹
    ENEMY3,         // 레어 몹
    ENEMY2,         // 엘리트 몹
    BOSS1,          // 지역1 보스(서풍지대)
    BOSS2,          // 지역2 보스(사막지대)
    BOSS3,          // 지역3 보스(빙하지대)
    BOSS4,          // 지역4 보스(화염지대)
    FINALBOSS,      // 최종보스
}


// 잘하는 부분 생각해보기 + 포지션 + 장르 고민해보기