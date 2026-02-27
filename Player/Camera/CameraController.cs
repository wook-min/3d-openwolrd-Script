using UnityEngine;
using Unity.Cinemachine;

public class CameraController : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] PCCameraComponent CameraComponent;

    [Header("카메라 피벗")]
    [SerializeField] Transform cameraPivot;

    [Header("카메라 회전 설정")]
    [SerializeField] float minPitch = -40f;
    [SerializeField] float maxPitch = 70f;

    [Header("시네머신 팔로우")]
    [SerializeField] CinemachineThirdPersonFollow follow;
    [Header("줌 설정")]
    [SerializeField] float zoomSpeed = 2f;
    [SerializeField] float minDist = 1.5f;
    [SerializeField] float maxDist = 4.0f;

    PCInputHandler handler;

    float yaw;
    float pitch;

    float curDist = 2f;
    float zoomValue = 0f;

    private void Awake()
    {
        if (!NullCheck.TryGet(gameObject, out handler)) return;
        if (!NullCheck.TryGet(gameObject, out CameraComponent)) return;
    }

    private void Update()
    {
        LookAround();
        HandleZoom();
    }

    private void LookAround()
    {
        if (CameraComponent.CurrentType != CameraType.Main)
            return;

        float sense = SettingsManager.Instance.CurrentSettings.mouseSensitivity;

        yaw += handler.MouseX * sense;
        pitch -= handler.MouseY * sense;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        cameraPivot.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private void HandleZoom()
    {
        float wheel = handler.zoom;
        if (Mathf.Abs(wheel) < 0.01f) return;

        if (CameraComponent.CurrentType != CameraType.Main) return;
        if (follow == null) return;

        curDist -= wheel * zoomSpeed;

        curDist = Mathf.Clamp(curDist, minDist, maxDist);
        follow.CameraDistance = curDist;

    }

}
