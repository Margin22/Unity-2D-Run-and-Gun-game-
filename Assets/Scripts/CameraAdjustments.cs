using UnityEngine;

public class CameraAdjustments : MonoBehaviour
{
    [Header("Target Aspect Ratio (Width / Height)")]
    public float cameraAspectRatioWidth = 16f;
    public float cameraAspectRatioHeight = 9f;

    private Camera _cam;

    private void Awake()
    {
        _cam = GetComponent<Camera>();
    }

    private void Start()
    {
        ApplyFixedAspectRatio();
    }
    private void ApplyFixedAspectRatio()
    {
        if (_cam == null || cameraAspectRatioHeight == 0f)
        {
            return;
        }

        float targetAspect = cameraAspectRatioWidth / cameraAspectRatioHeight;
        float windowAspect = (float)Screen.width / Screen.height;

        float scaleHeight = windowAspect / targetAspect;

        if (scaleHeight < 1.0f)
        {
            Rect rect = _cam.rect;
            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0f;
            rect.y = (1.0f - scaleHeight) * 0.5f;
            _cam.rect = rect;
        }
        else
        {
            float scaleWidth = 1.0f / scaleHeight;

            Rect rect = _cam.rect;
            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) * 0.5f;
            rect.y = 0f;
            _cam.rect = rect;
        }
    }
}
