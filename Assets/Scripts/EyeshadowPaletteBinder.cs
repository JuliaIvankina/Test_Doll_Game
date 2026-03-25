using UnityEngine;

public class EyeshadowPaletteBinder : MonoBehaviour
{
    [SerializeField] private EyeshadowStageController eyeshadowStageController;
    [SerializeField] private EyeshadowColorButton[] colorButtons;

    private void Awake()
    {
        foreach (var button in colorButtons)
        {
            if (button != null)
            {
                button.Clicked += OnColorClicked;
            }
        }
    }

    private void OnDestroy()
    {
        foreach (var button in colorButtons)
        {
            if (button != null)
            {
                button.Clicked -= OnColorClicked;
            }
        }
    }

    private void OnColorClicked(Color color)
    {
        if (eyeshadowStageController != null)
        {
            eyeshadowStageController.SelectColor(color);
        }
    }
}
