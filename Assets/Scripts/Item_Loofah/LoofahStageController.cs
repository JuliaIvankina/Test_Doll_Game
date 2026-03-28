using UnityEngine;
using UnityEngine.UI;

public class LoofahStageController : MonoBehaviour
{
    [Header("Overlays To Clear")]
    [SerializeField] private Image eyeshadowOverlay;
    [SerializeField] private Image lipsOverlay;
    [SerializeField] private Image blushOverlay;

    [Header("Acne Restore")]
    [SerializeField] private Image acneOverlay;

    [Header("Optional Preview Reset")]
    [SerializeField] private Image toolPreviewEyeshadow;
    [SerializeField] private Image toolPreviewLipstickTip;
    [SerializeField] private Image rightPageLipstickTip;
    [SerializeField] private Image toolPreviewBrushTip;

    [Header("Reset")]
    [SerializeField] private Color defaultPreviewColor = Color.white;

    private bool _isClearing;

    public void OnLoofahClicked()
    {
        if (_isClearing)
            return;

        _isClearing = true;

        ClearOverlay(eyeshadowOverlay);
        ClearOverlay(lipsOverlay);
        ClearOverlay(blushOverlay);

        RestoreAcne();

        ResetPreview(toolPreviewEyeshadow);
        ResetPreview(toolPreviewLipstickTip);
        ResetPreview(rightPageLipstickTip);
        ResetPreview(toolPreviewBrushTip);

        _isClearing = false;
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

    private void RestoreAcne()
    {
        if (acneOverlay == null)
            return;

        acneOverlay.enabled = true;

        Color c = acneOverlay.color;
        c.a = 1f;
        acneOverlay.color = c;
    }

    private void ResetPreview(Image img)
    {
        if (img == null)
            return;

        img.color = defaultPreviewColor;
    }
}