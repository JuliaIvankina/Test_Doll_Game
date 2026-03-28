using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BrushStageController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DragObjectController dragObjectController;
    [SerializeField] private FaceZone faceZone;
    [SerializeField] private Image targetOverlay;
    [SerializeField] private BrushColorButton[] colorButtons;

    [Header("Preview")]
    [SerializeField] private Image toolPreviewBrushTip;

    [Header("Points")]
    [SerializeField] private RectTransform defaultDragPoint;
    [SerializeField] private RectTransform paletteTouchPoint;
    [SerializeField] private RectTransform brushStartPoint;
    [SerializeField] private RectTransform returnPoint;

    [Header("Visual")]
    [SerializeField] private Sprite brushSprite;
    [SerializeField] private Image brushTipTint;

    [Header("Timing")]
    [SerializeField] private float paletteTouchDelay = 0.3f;
    [SerializeField] private float applyDelay = 0.2f;

    [Header("Apply")]
    [SerializeField] private float appliedAlpha = 0.85f;

    private StageState _currentState = StageState.Idle;
    private Color _selectedColor = Color.white;
    private bool _hasColor;
    private Coroutine _flowRoutine;

    private void Awake()
    {
        if (colorButtons != null)
        {
            foreach (var btn in colorButtons)
            {
                if (btn != null)
                    btn.Clicked += SelectColor;
            }
        }

        if (dragObjectController != null)
        {
            dragObjectController.SubscribeToDragEnd(OnDragEnded);
            dragObjectController.EnableDrag(false);
        }
    }

    private void Start()
    {
        if (dragObjectController != null)
        {
            dragObjectController.SetVisible(false);
            dragObjectController.EnableDrag(false);

            if (defaultDragPoint != null)
                dragObjectController.DragRectTransform.position = defaultDragPoint.position;
        }

        if (targetOverlay != null)
            targetOverlay.enabled = false;

        if (brushTipTint != null)
        {
            brushTipTint.enabled = false;
            brushTipTint.color = Color.white;
        }

        if (toolPreviewBrushTip != null)
            toolPreviewBrushTip.color = Color.white;
    }

    private void OnDestroy()
    {
        if (colorButtons != null)
        {
            foreach (var btn in colorButtons)
            {
                if (btn != null)
                    btn.Clicked -= SelectColor;
            }
        }

        if (dragObjectController != null)
            dragObjectController.UnsubscribeFromDragEnd(OnDragEnded);
    }

    public void SelectColor(Color color)
    {
        if (_currentState == StageState.Applying || _currentState == StageState.ReturningItem)
            return;

        _selectedColor = color;
        _hasColor = true;

        Color previewColor = _selectedColor;
        previewColor.a = 1f;

        // Красим только кончик превью-кисти
        if (toolPreviewBrushTip != null)
            toolPreviewBrushTip.color = previewColor;

        // Красим только кончик drag-кисти
        if (brushTipTint != null)
        {
            brushTipTint.enabled = true;
            brushTipTint.color = previewColor;
        }

        if (_currentState == StageState.Dragging)
            return;

        if (dragObjectController == null)
            return;

        if (_flowRoutine != null)
        {
            StopCoroutine(_flowRoutine);
            _flowRoutine = null;
        }

        dragObjectController.SetVisible(true);

        if (brushSprite != null)
            dragObjectController.SetSprite(brushSprite);

        if (defaultDragPoint != null)
            dragObjectController.DragRectTransform.position = defaultDragPoint.position;

        _flowRoutine = StartCoroutine(BrushFlowRoutine());
    }

    private IEnumerator BrushFlowRoutine()
    {
        _currentState = StageState.TakingItem;

        if (dragObjectController == null)
            yield break;

        dragObjectController.EnableDrag(false);

        if (paletteTouchPoint != null)
            yield return dragObjectController.MoveToPoint(paletteTouchPoint);

        yield return new WaitForSeconds(paletteTouchDelay);

        _currentState = StageState.MovingToFaceStart;

        if (brushStartPoint != null)
            yield return dragObjectController.MoveToPoint(brushStartPoint);

        _currentState = StageState.Dragging;
        dragObjectController.EnableDrag(true);

        _flowRoutine = null;
    }

    private void OnDragEnded()
    {
        if (_currentState != StageState.Dragging)
            return;

        if (IsDroppedOnFace())
            StartCoroutine(ApplyRoutine());
        else
            StartCoroutine(ReturnToStartRoutine());
    }

    private bool IsDroppedOnFace()
    {
        if (faceZone == null || dragObjectController == null || dragObjectController.DragRectTransform == null)
            return false;

        RectTransform faceRect = faceZone.GetComponent<RectTransform>();
        if (faceRect == null)
            return false;

        Vector2 screenPoint =
            RectTransformUtility.WorldToScreenPoint(null, dragObjectController.DragRectTransform.position);

        return RectTransformUtility.RectangleContainsScreenPoint(faceRect, screenPoint, null);
    }

    private IEnumerator ApplyRoutine()
    {
        _currentState = StageState.Applying;
        dragObjectController.EnableDrag(false);

        RectTransform brush = dragObjectController.DragRectTransform;
        Vector3 start = brush.position;
        Vector3 left = start + new Vector3(-20f, 15f, 0f);
        Vector3 right = start + new Vector3(20f, 10f, 0f);

        yield return LerpMove(brush, start, left, 0.1f);
        yield return LerpMove(brush, left, right, 0.1f);
        yield return LerpMove(brush, right, start, 0.1f);

        yield return new WaitForSeconds(applyDelay);

        if (_hasColor && targetOverlay != null)
        {
            Color appliedColor = _selectedColor;
            appliedColor.a = appliedAlpha;
            targetOverlay.color = appliedColor;
            targetOverlay.enabled = true;
        }

        _currentState = StageState.ReturningItem;

        if (returnPoint != null)
            yield return dragObjectController.MoveToPoint(returnPoint);

        if (defaultDragPoint != null)
            yield return dragObjectController.MoveToPoint(defaultDragPoint);

        dragObjectController.SetVisible(false);

        if (brushTipTint != null)
        {
            brushTipTint.enabled = false;
            brushTipTint.color = Color.white;
        }

        _currentState = StageState.Idle;
    }

    private IEnumerator ReturnToStartRoutine()
    {
        dragObjectController.EnableDrag(false);

        if (brushStartPoint != null)
            yield return dragObjectController.MoveToPoint(brushStartPoint);

        _currentState = StageState.Dragging;
        dragObjectController.EnableDrag(true);
    }

    private IEnumerator LerpMove(RectTransform target, Vector3 from, Vector3 to, float duration)
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            target.position = Vector3.Lerp(from, to, t / duration);
            yield return null;
        }

        target.position = to;
    }
}
