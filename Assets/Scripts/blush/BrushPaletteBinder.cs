using UnityEngine;

public class BrushPaletteBinder : MonoBehaviour
{
    [SerializeField] private BrushColorButton[] buttons;
    [SerializeField] private BrushStageController stageController;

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
