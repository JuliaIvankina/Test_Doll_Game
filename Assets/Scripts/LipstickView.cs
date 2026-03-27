using UnityEngine;
using UnityEngine.UI;

public class LipstickView : MonoBehaviour
{
    [SerializeField] private Image lipsImage;
    [SerializeField] private float appliedAlpha = 0.9f;

    public void SetColor(Color color)
    {
        if (lipsImage == null)
        {
            Debug.LogError("[LipstickView] lipsImage is null", this);
            return;
        }

        color.a = appliedAlpha;
        lipsImage.color = color;
    }

    public void Show()
    {
        if (lipsImage == null)
        {
            Debug.LogError("[LipstickView] lipsImage is null", this);
            return;
        }

        lipsImage.enabled = true;
    }

    public void Hide()
    {
        if (lipsImage != null)
            lipsImage.enabled = false;
    }
}
