using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 하나의 대화 세트를 담는 컨테이너(DialogLine을 리스트로 저장)
/// </summary>
[System.Serializable]
public class DialogData
{
    public string leftCharacter;
    public string rightCharacter;
    public List<DialogLine> lines = new();
}
