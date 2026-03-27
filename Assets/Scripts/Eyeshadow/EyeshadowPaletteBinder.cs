using UnityEngine;

public class EyeshadowPaletteBinder : MonoBehaviour
{
    [SerializeField] private EyeshadowColorButton[] buttons;
    [SerializeField] private EyeshadowStageController stageController;

    private void Awake()
    {
        if (buttons == null || stageController == null)
            return;

        foreach (var button in buttons)
        {
            if (button == null)
                continue;

            button.Clicked += stageController.SelectColor;
        }
    }

    private void OnDestroy()
    {
        if (buttons == null || stageController == null)
            return;

        foreach (var button in buttons)
        {
            if (button == null)
                continue;

            button.Clicked -= stageController.SelectColor;
        }
    }
}