using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class SaveImage : MonoBehaviour
{
    [Header("캡처할 UI Image")]
    public Image targetImage;

    [Header("캡처용 Camera")]
    public Camera captureCamera;

    [Header("RenderTexture 해상도")]
    public int width = 1024;
    public int height = 1024;

    private RenderTexture rt;

    private void Start()
    {
        if (targetImage == null || captureCamera == null)
        {
            Debug.LogError("Image와 Camera를 연결하세요.");
            return;
        }

        // RenderTexture 생성
        rt = new RenderTexture(width, height, 24);
        captureCamera.targetTexture = rt;

        // 5조각 저장
        for (int i = 0; i < 5; i++)
        {
            targetImage.fillOrigin = i;       // Fill Origin 변경
            targetImage.fillAmount = 0.2f;    // 72도
            CaptureSlice(i);
        }

        captureCamera.targetTexture = null;
        rt.Release();
    }

    private void CaptureSlice(int index)
    {
        // 카메라 렌더링
        captureCamera.Render();

        // RenderTexture → Texture2D
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();
        RenderTexture.active = null;

        // PNG 저장
        string path = Path.Combine(Application.persistentDataPath, $"donut_piece_{index}.png");
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Debug.Log($"Saved: {path}");

        Destroy(tex);
    }
}