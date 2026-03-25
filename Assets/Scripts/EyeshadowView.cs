using UnityEngine;
using UnityEngine.UI;

public class EyeshadowView : MonoBehaviour
{
    [SerializeField] private Image eyeshadowImage;
    [SerializeField] private float appliedAlpha = 0.85f;

    private void Reset()
    {
        if (eyeshadowImage == null)
            eyeshadowImage = GetComponent<Image>();
    }

    public void SetColor(Color color)
    {
        if (eyeshadowImage == null)
        {
            Debug.LogError("[EyeshadowView] Eyeshadow Image is not assigned.", this);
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
            Debug.LogError("[EyeshadowView] Eyeshadow Image is not assigned.", this);
            return;
        }

        eyeshadowImage.enabled = true;
        Debug.Log("[EyeshadowView] Show()", this);
    }

    public void Hide()
    {
        if (eyeshadowImage == null)
        {
            Debug.LogError("[EyeshadowView] Eyeshadow Image is not assigned.", this);
            return;
        }

        eyeshadowImage.enabled = false;
        Debug.Log("[EyeshadowView] Hide()", this);
    }
}