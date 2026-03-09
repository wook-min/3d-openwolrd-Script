using UnityEngine;
using Unity.Cinemachine;

public class CameraController : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] PCCameraComponent CameraComponent;

    [Header("카메라 피벗")]
    [SerializeField] Transform cameraPivot;

    [Header("시네머신 팔로우")]
    [SerializeField] CinemachineFollow follow;
    [Header("줌 설정")]
    [SerializeField] float zoomSpeed = 2f;
    [SerializeField] float minDist = -3f;
    [SerializeField] float maxDist = -1f;

    PCInputHandler handler;

    float yaw;
    float pitch;

    float curDist = -2f;
    float targetDist = -2f;


    private void Awake()
    {
        if (!NullCheck.TryGet(gameObject, out handler)) return;
        if (!NullCheck.TryGet(gameObject, out CameraComponent)) return;
    }

    private void Start()
    {
        curDist = follow.FollowOffset.z;
        targetDist = curDist;
    }

    private void Update()
    {
        HandleZoom();
    }


    private void HandleZoom()
    {
        if (CameraComponent.CurrentType != CameraType.Main) return;
        if (follow == null) return;

        float wheel = handler.zoom;
        if (Mathf.Abs(wheel) > 0.01f)
        {
            targetDist -= wheel * zoomSpeed;
            targetDist = Mathf.Clamp(targetDist, minDist, maxDist);
        }

        curDist = Mathf.Lerp(curDist, targetDist, 10f * Time.deltaTime);

        Vector3 offset = follow.FollowOffset;
        offset.z = curDist;
        follow.FollowOffset = offset;

    }

}
