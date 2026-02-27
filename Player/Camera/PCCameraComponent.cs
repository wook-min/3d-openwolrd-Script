using System.Collections.Generic;
using UnityEngine;
using  Unity.Cinemachine;
using System;


#if UNITY_EDITOR
using UnityEditor;
#endif

public class PCCameraComponent : MonoBehaviour
{
    [Header("허브")]
    [SerializeField] CharacterComponent hub;

    [Header("카메라 리스트")]
    [SerializeField] List<CinemachineCamera> cameraList;

    [Header("카메라 블렌드 타임")]
    [SerializeField] float blendTime;

    Dictionary<string, CinemachineCamera> cameraDic = new();

    public CameraType CurrentType { get; private set; } = CameraType.Main;
    public CinemachineCamera CurrentCamera { get; private set; }

    CameraMode camMode = CameraMode.PC;

    #region 임시 카메라 키
    public const string mainCam = "MainCam";
    public const string zoomCam = "ZoomCam";
    public const string pcCutSceneCam = "PCCutSceneCam";
    public const string zombieTopCam = "ZombieTopCam";
    public const string zombieSideCam = "ZombieSideCam";

    #endregion


    private void Awake()
    {
        DicInit();
    }

    private void Start()
    {
        ChangeCamera(mainCam);
    }
    private void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Space))
        {
            camMode = camMode == CameraMode.PC ? CameraMode.Zombie : CameraMode.PC;
        }

        if (camMode == CameraMode.PC)
        {
            if (Input.GetKeyDown(KeyCode.F1))
            {
                ChangeCamera(mainCam);
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.F1))
            {
                ChangeCamera(zombieTopCam);
            }
            else if (Input.GetKeyDown(KeyCode.F2))
            {
                ChangeCamera(zombieSideCam);
            }
        }

#endif
    }

    private void DicInit()
    {

        CinemachineCamera[] cineCams = FindObjectsByType<CinemachineCamera>
            (FindObjectsSortMode.InstanceID);

        foreach (var cineCam in cineCams)
        {
            if (cameraList.Contains(cineCam)) continue;

            cameraList.Add(cineCam);
        }

        if (cameraList.Count > 0)
        {
            foreach (var camera in cameraList)
            {
                if (camera.TryGetComponent<CameraKeyHandler>(out var key))
                {
                    string keyStr = key.GetKey();
                    CameraType type = key.GetCameraType();

                    if (cameraDic.ContainsKey(keyStr))
                    {
                        Debug.Log($"[PCCameraComponent] CameraDic에 이미 {keyStr} key 존재");
                        continue;
                    }
                    cameraDic.Add(keyStr, camera);
                    Debug.Log($"Camera 추가 {camera.name}");
                }
            }
        }
    }


    public void ChangeCamera(string key)
    {

        if (!cameraDic.TryGetValue(key, out var camera))
        {
            Debug.LogError($"[PCCameraComponent] {key}가 camera로 변환 실패");
            return;
        }

        if (CurrentCamera == camera) return;

        if (CurrentCamera != null)
            CurrentCamera.Priority = 0;

        camera.Priority = 10;

        if (!camera.TryGetComponent<CameraKeyHandler>(out var handler))
        {
            Debug.LogError($"[PCCameraComponent] {camera.name}에 handler 없음");
            return;
        }

        var type = handler.GetCameraType();

        if (type == CameraType.Main)
          camera.Lens.FieldOfView = SettingsManager.Instance.CurrentSettings.fovValue;

        if (type == CameraType.ZombieFollow)
            camMode = CameraMode.Zombie;
        else
            camMode = CameraMode.PC;

        CurrentCamera = camera;
        CurrentType = type;
    }

    #region 타임라인용 함수
    public void SetCameraPos(Vector3 pos)
    {
        if (CurrentType != CameraType.PCCutScene) return;
        CurrentCamera.transform.position = pos;
    }

    public void SetCameraFoV(float fov)
    {
        if (CurrentType != CameraType.PCCutScene ||
            CurrentCamera == null) return;

        var lens = CurrentCamera.Lens;
        lens.FieldOfView = fov;
        CurrentCamera.Lens = lens;
    }

    public void EnterCutScene()
    {
        ChangeCamera(pcCutSceneCam);
    }

    public void ExitCutScene()
    {
        ChangeCamera(mainCam);
    }
    #endregion
}

public enum CameraType
{
    Main,
    Zoom,
    PCCutScene,
    ZombieFollow
}

public enum CameraMode
{
    PC,
    Zombie
}
