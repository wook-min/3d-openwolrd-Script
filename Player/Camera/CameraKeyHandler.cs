using UnityEngine;

public class CameraKeyHandler : MonoBehaviour
{
    [SerializeField] string key;
    [SerializeField] CameraType type;

    public string GetKey()
        => key;

    public CameraType GetCameraType()
        => type;

}
