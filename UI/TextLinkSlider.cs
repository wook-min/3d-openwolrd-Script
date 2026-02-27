using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextLinkSlider : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_InputField inputField;

    [Header("범위 값 설정")]
    [SerializeField] private int minRange;
    [SerializeField] private int maxRange;
    [SerializeField] private float changeTime = 0.2f;

    private float originValue;
    private Coroutine lerpRoutine;


    private void OnEnable()
    {
        slider.onValueChanged.AddListener(_ => SliderToText());
        inputField.onSelect.AddListener(_ => EnterField());
        inputField.onEndEdit.AddListener(ExitField);
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveAllListeners();
        inputField.onSelect.RemoveAllListeners();
        inputField.onEndEdit.RemoveAllListeners();
    }

    public void EnterField()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        originValue = slider.value;
    }

    public void ExitField(string value)
    {
        FieldToSlider(value);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void SliderToText()
    {
        inputField.text = sliderToint().ToString();
    }
  
    private int sliderToint()
    {
        return (int)(slider.value * (float)(maxRange - minRange) + minRange);
    }

    private void FieldToSlider(string value)
    {
        if (int.TryParse(value, out int num))
        {
            num = Mathf.Clamp(num, minRange, maxRange);
            float current = slider.value;

            if (lerpRoutine != null)
                StopCoroutine(lerpRoutine);

            lerpRoutine = StartCoroutine(LerpChange(current, (float)num));
            inputField.text = num.ToString();
        }
        else
        {
            DebugLogger.Warn("[TextLinkSlider] 범위를 벗어나 이전 값으로 설정합니다.");
            inputField.text = ((int)originValue).ToString();
        }
    }

    private IEnumerator LerpChange(float startValue, float endValue)
    {

        float time = 0f;
        
        while (time < changeTime)
        {
            time += Time.deltaTime;
            float t = time / changeTime;
            slider.value = Mathf.Lerp(startValue, endValue, t);
            yield return null;
        }

        slider.value = endValue;
    }
}
