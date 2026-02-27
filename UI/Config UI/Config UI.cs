using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ConfigUI : MonoBehaviour
{
    [Header("일반(General)")]
    [SerializeField] private Button generalButton;
    [SerializeField] private GameObject generalPanel;

    [Header("디스플레이")]
    [SerializeField] private Button displayButton;
    [SerializeField] private GameObject displayPanel;

    [Header("오디오")]
    [SerializeField] private Button audioButton;
    [SerializeField] private GameObject audioPanel;

    [Header("컨트롤")]
    [SerializeField] private Button controlButton;
    [SerializeField] private GameObject controlPanel;

    [Header("탭 필")]
    [SerializeField] private FillManager fillManager;

    public bool IsInit { get; private set; } = false;

    private GameObject currentObject = null;

    private void Start()
    {
        if (!IsInit)
        {
            StartCoroutine(delayInit());
        }
    }

    private IEnumerator delayInit()
    {
        yield return new WaitUntil(() => fillManager.IsInit);
        generalButton.onClick.AddListener(OpenGeneral);
        displayButton.onClick.AddListener(OpenDisplay);
        audioButton.onClick.AddListener(OpenAudio);
        controlButton.onClick.AddListener(OpenControl);

        IsInit = true;
    }

    private void OnDestroy()
    {
        generalButton.onClick.RemoveAllListeners();
        displayButton.onClick.RemoveAllListeners();
        audioButton.onClick.RemoveAllListeners();
        controlButton.onClick.RemoveAllListeners();
    }

    public void OpenGeneral()
    {
        if (currentObject != null)
            currentObject.SetActive(false);

        generalPanel.SetActive(true);
        currentObject = generalPanel;
    }

    public void OpenDisplay()
    {
        if (currentObject != null)
            currentObject.SetActive(false);

        displayPanel.SetActive(true);
        currentObject = displayPanel;
    }

    public void OpenAudio()
    {
        if (currentObject != null)
            currentObject.SetActive(false);

        audioPanel.SetActive(true);
        currentObject = audioPanel;
    }

    public void OpenControl()
    {
        if (currentObject != null)
            currentObject.SetActive(false);

        controlPanel.SetActive(true);
        currentObject = controlPanel;
    }

    public void OpenPanel(int index)
    {
        switch (index)
        {
            case 0: generalButton.onClick.Invoke(); break;
            case 1: displayButton.onClick.Invoke(); break;
            case 2: audioButton.onClick.Invoke(); break;
            case 3: controlButton.onClick.Invoke(); break;
            default: generalButton.onClick.Invoke(); break;
        }
    }
}
