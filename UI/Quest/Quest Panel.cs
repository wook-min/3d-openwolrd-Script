using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestPanel : MonoBehaviour
{
    [Header("구성 요소")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Image descriptionImage;

    public void SetTitle(string text)
    {
        titleText.text = text;
    }

    public void SetDesText(string text)
    {
        descriptionText.text = text;
    }

    public void SetDesImage(Sprite sprite)
    {
        descriptionImage.sprite = sprite;
    }

}
