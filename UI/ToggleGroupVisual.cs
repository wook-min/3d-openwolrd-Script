using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToggleGroupVisual : MonoBehaviour
{
    [System.Serializable]
    public class ToggleVisualPair
    {
        public Toggle toggle;
        public Image image;
    }
    [Header("토글 + 이미지 리스트")]
    [SerializeField] List<ToggleVisualPair> toggleList;

    [Header("색상 설정")]
    [SerializeField] private Color activeColor = new(1f, 0.9f, 0.5f, 1f);
    [SerializeField] private Color inactiveColor = new(0f, 0f, 0f, 0.5f);

    public IReadOnlyList<ToggleVisualPair> Pairs => toggleList;

    private void OnEnable()
    {
        foreach (var pair in toggleList)
        {
            if (pair.toggle == null || pair.image == null)
                continue;

            pair.toggle.onValueChanged.AddListener(isOn =>
            OnToggleChanged(pair.image, (isOn)));
        }
    }

    private void OnDisable()
    {
        foreach (var pair in toggleList)
        {
            if (pair.toggle == null || pair.image == null)
                continue;

            pair.toggle.onValueChanged.RemoveAllListeners();
        }
    }


    private void OnToggleChanged(Image image, bool isOn)
    {
        image.color = isOn ? activeColor : inactiveColor;
    }

    public void RefreshVisuals()
    {
        foreach (var pair in toggleList)
        {
            if (pair.toggle != null && pair.image != null)
                OnToggleChanged(pair.image, pair.toggle.isOn);
        }
    }

    public void ForceSetVisual(int index)
    {
        for (int i = 0; i < toggleList.Count; i++)
        {
            toggleList[i].toggle.SetIsOnWithoutNotify(i == index);
        }

        RefreshVisuals();
    }

    public void SetToggle(int index, bool isOn)
    {
        if (toggleList[index].toggle != null)
        {
            toggleList[index].toggle.isOn = isOn;
        }
    }

    public int GetToggleActive()
    {
        int activeIndex = toggleList.FindIndex(p => p.toggle != null && p.toggle.isOn);
        return activeIndex;
    }

    public Toggle GetFirstToggle()
    {
        return toggleList[0].toggle;
    }

}
