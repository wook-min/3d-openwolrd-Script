using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class PointerClickEvent : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public event Action<bool> OnClickChanged;

    public void OnPointerDown(PointerEventData eventData)
    {
        OnClickChanged?.Invoke(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        OnClickChanged?.Invoke(false);
    }
}
