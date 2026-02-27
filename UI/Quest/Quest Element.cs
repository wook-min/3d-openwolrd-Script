
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class QuestElement : MonoBehaviour
{
    [Header("구성 요소")]
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private Image filledImage;
    [SerializeField] private Button button;

    private void OnDestroy()
    {
        button.onClick.RemoveAllListeners();
    }

    public void SetFilledImage(bool isOn)
    {
        filledImage.gameObject.SetActive(isOn);
    }

    public void SetText(string text)
    {
        this.text.text = text;
    }

    public void AddAction(Action action)
    {
        button.onClick.AddListener(() => action?.Invoke());
    }

    public void RemoveAction()
    {
        button.onClick.RemoveAllListeners();
    }
}
