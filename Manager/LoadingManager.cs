using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static SceneManaged;


/// <summary>
/// 로딩 사이사이 보여줄 씬 이미지와 툴팁을 불러주는 매니저
/// </summary>
public class LoadingManager : MonoBehaviour
{
    // TODO: JSON으로 툴팁 텍스트를 불러오게 하는게 더 좋지요.
    [SerializeField]
    private List<LoadingImageData> loadingImageDataList;

    public Scrollbar loadingBar;
    public TextMeshProUGUI tooltipText;
    public Image loadingImage;

    private List<LocalizedText> currentTips;
    private int currentTipIndex = 0;

    private Dictionary<SceneState, List<LocalizedText>> tooltipData = new()
    {
        {
            SceneState.Field_Desert, new List<LocalizedText>
            {
                new () { Korean = "", English = ""},
                new () { Korean = "", English = ""},
                new () { Korean = "", English = ""},
            }
        },
        {
            SceneState.Dungeon_Desert, new List<LocalizedText>
            {
                new LocalizedText { Korean = "", English = ""},
                new LocalizedText { Korean = "", English = ""},
                new LocalizedText { Korean = "", English = ""},

            }
        },
        {
            SceneState.Field_Forest, new List<LocalizedText>
            {
                new LocalizedText { Korean = "", English = ""},
                new LocalizedText { Korean = "", English = ""},
                new LocalizedText { Korean = "", English = ""},

            }
        },
        {
            SceneState.Dungeon_Forest, new List<LocalizedText>
            {
                new LocalizedText { Korean = "", English = ""},
                new LocalizedText { Korean = "", English = ""},
                new LocalizedText { Korean = "", English = ""},

            }
        },
        {
            SceneState.Tutorial_Cave, new List<LocalizedText>
            {
                new LocalizedText { Korean = "", English = ""},
                new LocalizedText { Korean = "", English = ""},
                new LocalizedText { Korean = "", English = ""},

            }
        },
        {
            SceneState.Village, new List<LocalizedText>
            {
                new LocalizedText { Korean = "", English = ""},
                new LocalizedText { Korean = "", English = ""},
                new LocalizedText { Korean = "", English = ""},

            }
        },
    };

    private Dictionary<SceneState, List<Sprite>> loadingImages;

    private void Awake()
    {
        loadingImages = loadingImageDataList.ToDictionary(x => x.sceneState, x => x.images);
    }

    private void Start()
    {
        SceneState nextScene = SceneManaged.Instance.TargetScene;

        SetLoadingImage(nextScene);

        if (tooltipData.ContainsKey(nextScene))
            currentTips = tooltipData[nextScene];
        else
            currentTips
                = new() { new LocalizedText { Korean = "기본팁", English = "Default Tip" } };

        tooltipText.text = currentTips[currentTipIndex].GetText(LanguageManager.CurrentLanguage);

        if (SettingsManager.Instance.CurrentSettings.autoTooltip)
        {
            InvokeRepeating(nameof(NextTooltip), 5f, 5f);
        }
        else
        {
            if (Input.GetButtonDown("Fire1"))
                NextTooltip();
        }

        StartCoroutine(SceneManaged.Instance.StartActualSceneLoad());
    }

    void NextTooltip()
    {
        currentTipIndex = (currentTipIndex + 1) % currentTips.Count;
        tooltipText.text = currentTips[currentTipIndex].GetText(LanguageManager.CurrentLanguage);
    }

    void SetLoadingImage(SceneState scene)
    {
        if (loadingImages.ContainsKey(scene))
        {
            var images = loadingImages[scene];
            if (images.Count > 0)
            {
                var randomImage = images[Random.Range(0, images.Count)];
                loadingImage.sprite = randomImage;
            }
        }
        else
        {
            DebugLogger.Warn($"No loading Images found for {scene}");
        }

        loadingImage.rectTransform.anchorMin = Vector2.zero;
        loadingImage.rectTransform.anchorMax = Vector2.one;
        loadingImage.rectTransform.offsetMin = Vector2.zero;
        loadingImage.rectTransform.offsetMax = Vector2.zero;
    }
}
