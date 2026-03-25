using UnityEngine;
using UnityEngine.UI;

public class EyeshadowView : MonoBehaviour
{
    [SerializeField] private Image eyeshadowImage;

    public void SetColor(Color color)
    {
        if (eyeshadowImage != null)
        {
            eyeshadowImage.color = color;
        }
    }

    public void Show()
    {
        if (eyeshadowImage != null)
        {
            eyeshadowImage.gameObject.SetActive(true);
        }
    }

    public void Hide()
    {
        if (eyeshadowImage != null)
        {
            eyeshadowImage.gameObject.SetActive(false);
        }
    }
}
