using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 키보드 버튼에 들어가는 키매칭 스크립트를 바로 호출하는 스크립트입니다.
/// </summary>
public class KeyButtonListener : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image image;
    [SerializeField] private string keyID;

    public Button Button => button;
    public Image Image => image;
    public string KeyID => keyID;

    private bool isInit = false;

    public event Action<string> OnSelectButton;

    private void OnEnable()
    {
        if (!isInit)
        {
            button.onClick.AddListener(OnClick);

            isInit = true;
        }
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(OnClick);
    }

    public void OnClick()
    {
        OnSelectButton?.Invoke(keyID);
    }
}
    
