using UnityEngine;
using UnityEngine.UI;

public class EyeshadowView : MonoBehaviour
{
    [SerializeField] private Image leftEyeImage;
    [SerializeField] private Image rightEyeImage;

    public void SetColor(Color color)
    {
        if (leftEyeImage != null)
            leftEyeImage.color = color;

        if (rightEyeImage != null)
            rightEyeImage.color = color;
    }

    public void Show()
    {
        if (leftEyeImage != null)
            leftEyeImage.gameObject.SetActive(true);

        if (rightEyeImage != null)
            rightEyeImage.gameObject.SetActive(true);
    }

    public void Hide()
    {
        if (leftEyeImage != null)
            leftEyeImage.gameObject.SetActive(false);

        if (rightEyeImage != null)
            rightEyeImage.gameObject.SetActive(false);
    }
}
