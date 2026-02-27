using UnityEngine;

[CreateAssetMenu(fileName = "KeyBoardData", menuName = "Scriptable Objects/KeyBoardData")]
public class KeyBoardData : ScriptableObject
{
    public Sprite keySprite;                // 키 이미지
    public float spriteSize;                // 키 사이즈(가로, 세로는 100 고정)
    public KeyString keyName;               // 키 이름
}
