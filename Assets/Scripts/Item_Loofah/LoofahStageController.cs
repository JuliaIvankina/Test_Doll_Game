using UnityEngine;
using UnityEngine.UI;

public class LoofahStageController : MonoBehaviour
{
    [Header("Loofah")]
    [SerializeField] private Button loofahButton;

    [Header("Overlays To Clear")]
    [SerializeField] private Image eyeshadowOverlay;
    [SerializeField] private Image lipsOverlay;
    [SerializeField] private Image blushOverlay;
    [SerializeField] private Image acneOverlay;

    [Header("Optional Preview Reset")]
    [SerializeField] private Image toolPreviewEyeshadow;
    [SerializeField] private Image toolPreviewLipstickTip;
    [SerializeField] private Image rightPageLipstickTip;
    [SerializeField] private Image toolPreviewBrushTip;

    [Header("Reset")]
    [SerializeField] private Color defaultPreviewColor = Color.white;

    private void Awake()
    {
        if (loofahButton != null)
            loofahButton.onClick.AddListener(OnLoofahClicked);
    }

    private void OnDestroy()
    {
        if (loofahButton != null)
            loofahButton.onClick.RemoveListener(OnLoofahClicked);
    }

    private void OnLoofahClicked()
    {
        ClearOverlay(eyeshadowOverlay);
        ClearOverlay(lipsOverlay);
        ClearOverlay(blushOverlay);
        ClearOverlay(acneOverlay);

        ResetPreview(toolPreviewEyeshadow);
        ResetPreview(toolPreviewLipstickTip);
        ResetPreview(rightPageLipstickTip);
        ResetPreview(toolPreviewBrushTip);
    }

    private void ClearOverlay(Image img)
    {
        if (img == null)
            return;

        img.enabled = false;

        Color c = img.color;
        c.a = 0f;
        img.color = c;
    }

    private void ResetPreview(Image img)
    {
        if (img == null)
            return;

        img.color = defaultPreviewColor;
    }
}