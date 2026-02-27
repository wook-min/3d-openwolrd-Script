using System;
using UnityEngine;
using UnityEngine.UI;

public class TabFilled : MonoBehaviour
{
    [Header("탭 채울 이미지와 버튼")]
    [SerializeField] private GameObject filledImage;
    [SerializeField] private Button button;

    public Button Button => button;


    public void SetSelected(bool isSelected)
    {
        filledImage.SetActive(isSelected);
    }

    public void Init(int index, Action<int> onClick)
    {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick(index));
    }

}
