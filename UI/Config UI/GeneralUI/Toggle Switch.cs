using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 토글 프리팹용 스크립트. 아이폰의 온 오프 클릭이랑 유사하게.
/// </summary>
public class ToggleSwitch : MonoBehaviour
{
    [Header("세팅")]
    [SerializeField] private Toggle toggle;
    [SerializeField] private Image baseImage;
    [SerializeField] private Image button;
    [SerializeField] private Image fillImage;
    [SerializeField] private RectTransform handle;
    [SerializeField] private float moveDuration = 0.2f;

    private Vector2 onPos;
    private Vector3 offPos;
    private Coroutine routine;

    private void Awake()
    {
        float halfWidth = (baseImage.rectTransform.rect.width - handle.rect.width) / 2f;
        offPos = new Vector2(-halfWidth, 0);
        onPos = new Vector2(halfWidth, 0);
    }

    private void OnEnable()
    {
        toggle.onValueChanged.AddListener(OnToggle);
        handle.anchoredPosition = toggle.isOn ? onPos : offPos;
        fillImage.fillAmount = toggle.isOn ? 1f : 0f;
    }

    private void OnDisable()
    {
        toggle.onValueChanged.RemoveAllListeners();
    }

    public void OnToggle(bool isOn)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(moveButton(isOn));
    }

    private IEnumerator moveButton(bool isOn)
    {
        Vector2 startPos = handle.anchoredPosition;
        Vector2 targetPos = isOn ? onPos : offPos;
        float time = 0;
        while (time < moveDuration)
        {
            float t = time / moveDuration;
            t = Mathf.SmoothStep(0, 1, t);
            if (isOn)
            {
                fillImage.fillAmount = t;
            }
            else
            {
                fillImage.fillAmount = 1f - t;
            }

            handle.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            time += Time.deltaTime;
            yield return null;
        }
        handle.anchoredPosition = targetPos;
        fillImage.fillAmount = isOn ? 1f : 0f;
    }

    // 초기에 General UI에서 설정하기 위해 호출하는 함수입니다.
    public void SetToggle(bool isOn)
    {
        toggle.isOn = isOn;
        handle.anchoredPosition = toggle.isOn ? onPos : offPos;
        fillImage.fillAmount = toggle.isOn ? 1f : 0f;
    }
}
