using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 대사창 초상화를 생성해주는 스크립트입니다.
/// </summary>
public class PortraitGenarator : MonoBehaviour
{
    private Dictionary<PortraitEnum, PortraitSO> portraitDict = new();
    [SerializeField] private Transform LeftGO;
    [SerializeField] private Transform rightGO;

    private PortraitEnum currentEnumLeft;
    private GameObject currentGOLeft;
    [SerializeField] private FaceControl leftControl;
    [SerializeField] private FaceControl rightControl;
    [SerializeField] private int leftLayer = 31;  // Portrait_Left
    [SerializeField] private int rightLayer = 30; // Portrait_Right

    private PortraitEnum currentEnumRight;
    private GameObject currentGORight;

    private void Start()
    {
        var allSO = Resources.LoadAll<PortraitSO>("SO/Portrait");
        DebugLogger.Log($"PortraitGenarator: Loaded {allSO.Length} PortraitSO assets.");

        foreach (var data in allSO)
        {
            DebugLogger.Log($"Loaded SO: {data.name} ({data.portraitEnum})");
            if (!portraitDict.ContainsKey(data.portraitEnum))
            {
                portraitDict.Add(data.portraitEnum, data);
            }
        }
    }

    public void ChangePortraitLeft(PortraitEnum portraitEnum)
    {
        if (currentEnumLeft == portraitEnum && currentGOLeft != null) return;

        if (currentGOLeft != null)
            PoolManager.Instance.ReturnToPool(currentGOLeft);


        if (!portraitDict.TryGetValue(portraitEnum, out var data))
        {
            DebugLogger.Warn($"Portrait not found for {portraitEnum}");
            return;
        }

        currentGOLeft = PoolManager.Instance.Get(data, LeftGO);
        currentGOLeft.transform.localPosition = Vector3.zero;
        currentGOLeft.transform.localRotation = Quaternion.identity;
        
        if(currentGOLeft.TryGetComponent<LayerSync>(out var sync))
        {
            sync.SetLayer(leftLayer);
        }

        currentGOLeft.SetActive(true);
        leftControl.SetAnimator(currentGOLeft.GetComponent<Animator>());


        currentEnumLeft = portraitEnum;
    }

    public void ChangePortraitRight(PortraitEnum portraitEnum)
    {
        if (currentEnumRight == portraitEnum && currentGORight != null) return;

        if (currentGORight != null)
            PoolManager.Instance.ReturnToPool(currentGORight);

        currentGORight = PoolManager.Instance.Get(portraitDict[portraitEnum], rightGO);
        currentGORight.transform.localPosition = Vector3.zero;
        currentGORight.transform.localRotation = Quaternion.identity;

        if (currentGORight.TryGetComponent<LayerSync>(out var sync))
        {
            sync.SetLayer(rightLayer);
        }
        
        currentGORight.SetActive(true);
        rightControl.SetAnimator(currentGORight.GetComponent<Animator>());

        currentEnumRight = portraitEnum;
    }
    //TODO: 레이아웃 태그 설정 해주기!!
}

public enum PortraitEnum
{
    MALE_MAIN,
    FEMALE_MAIN,
}

