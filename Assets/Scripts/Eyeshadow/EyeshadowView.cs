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
            Debug.LogError("[EyeshadowView] eyeshadowImage is null", this);
            return;
        }

        color.a = appliedAlpha;
        eyeshadowImage.color = color;

        Debug.Log($"[EyeshadowView] SetColor: {color}", this);
    }

    public void Show()
    {
        if (eyeshadowImage == null)
        {
            Debug.LogError("[EyeshadowView] eyeshadowImage is null", this);
            return;
        }

        eyeshadowImage.enabled = true;
        Debug.Log("[EyeshadowView] Show()", this);
    }

    public void Hide()
    {
        if (eyeshadowImage != null)
            eyeshadowImage.enabled = false;
    }
}