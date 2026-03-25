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
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
