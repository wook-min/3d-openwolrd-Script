using UnityEngine;

// 각 속성에 대응하는 반응을 하는 인터페이스 입니다. 각종 퍼즐 오브젝트나 기믹에 붙이세요.
public interface IElementInteractable
{
    void ApplyElement(ElementType type, float intensity);
}
