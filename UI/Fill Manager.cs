using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FillManager : MonoBehaviour
{
    [Header("채울 탭")]
    [SerializeField] private List<TabFilled> fillList;

    public bool IsInit { get; private set; } = false;
    private int currentActive = 0;

    private IEnumerator Start()
    {
        for (int i = 0; i < fillList.Count; i++)
        {
            fillList[i].Init(i, OnButtonClicked);

            fillList[i].SetSelected(false);
        }

        yield return null;

        IsInit = true;
    }

    private void OnDestroy()
    {
        foreach (var tab in fillList)
        {
            tab.Button.onClick.RemoveAllListeners();
        }
    }

    private void OnButtonClicked(int index)
    {
        currentActive = index;

        for (int i = 0; i < fillList.Count; i++)
        {
            bool isSelected = (i == index);
            fillList[i].SetSelected(isSelected);
        }
    }
   
}
