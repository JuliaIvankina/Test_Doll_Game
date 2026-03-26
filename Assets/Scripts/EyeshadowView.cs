using UnityEngine;
using UnityEngine.UI;

public class EyeshadowView : MonoBehaviour
{
    [SerializeField] private Image eyeshadowImage;
    [SerializeField] private float appliedAlpha = 0.85f;

    public void SetColor(Color color)
    {
        if (eyeshadowImage == null)
        {
            Debug.LogError("[EyeshadowView] Eyeshadow Image is not assigned.", this);
            return;
        }

        color.a = appliedAlpha;
        eyeshadowImage.color = color;
    }

    public void Show()
    {
        if (eyeshadowImage != null)
            eyeshadowImage.enabled = true;
    }

    public void Hide()
    {
        if (eyeshadowImage != null)
            eyeshadowImage.enabled = false;
    }
}