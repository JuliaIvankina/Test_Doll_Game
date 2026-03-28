using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LipstickStageController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button toolPreviewLipstick;
    [SerializeField] private DragObjectController dragObjectController;
    [SerializeField] private FaceZone faceZone;
    [SerializeField] private Image lipsImage;
    [SerializeField] private LipstickColorButton[] colorButtons;

    [Header("Preview")]
    [SerializeField] private Image toolPreviewLipstickTip;
    [SerializeField] private Image rightPageLipstickTip;

    [Header("Points")]
    [SerializeField] private RectTransform defaultDragPoint;
    [SerializeField] private RectTransform takeLipstickPoint;
    [SerializeField] private RectTransform lipsStartPoint;
    [SerializeField] private RectTransform lipstickReturnPoint;

    [Header("Visual")]
    [SerializeField] private Sprite lipstickSprite;
    [SerializeField] private float appliedAlpha = 0.9f;

    [Header("Timing")]
    [SerializeField] private float applyDelay = 0.2f;

    private StageState _currentState = StageState.Idle;
    private Color _selectedColor = new Color(0.9f, 0.25f, 0.45f, 1f);
    private bool _hasSelectedColor;

    private Coroutine _flowRoutine;
    private Image _currentSelectedTipImage;

    private void Awake()
    {
        if (toolPreviewLipstick != null)
            toolPreviewLipstick.onClick.AddListener(OnLipstickClicked);

        if (colorButtons != null)
        {
            foreach (var button in colorButtons)
            {
                if (button != null)
                    button.Clicked += OnColorSelected;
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
        if (lipsImage != null)
            lipsImage.enabled = false;

        if (dragObjectController != null)
        {
            dragObjectController.SetVisible(false);
            dragObjectController.EnableDrag(false);

            if (defaultDragPoint != null)
                dragObjectController.DragRectTransform.position = defaultDragPoint.position;
        }
    }

    private void OnDestroy()
    {
        if (toolPreviewLipstick != null)
            toolPreviewLipstick.onClick.RemoveListener(OnLipstickClicked);

        if (colorButtons != null)
        {
            foreach (var button in colorButtons)
            {
                if (button != null)
                    button.Clicked -= OnColorSelected;
            }
        }

        if (dragObjectController != null)
            dragObjectController.UnsubscribeFromDragEnd(OnDragEnded);
    }

    private void OnColorSelected(Color color, Image clickedTipImage)
    {
        if (_currentState == StageState.Applying || _currentState == StageState.ReturningItem)
            return;

        _selectedColor = color;
        _hasSelectedColor = true;

        Color previewColor = color;
        previewColor.a = 1f;

        if (toolPreviewLipstickTip != null)
            toolPreviewLipstickTip.color = previewColor;

        if (rightPageLipstickTip != null)
            rightPageLipstickTip.color = previewColor;

        if (_currentSelectedTipImage != null && _currentSelectedTipImage != clickedTipImage)
            _currentSelectedTipImage.color = Color.white;

        if (clickedTipImage != null)
        {
            clickedTipImage.color = previewColor;
            _currentSelectedTipImage = clickedTipImage;
        }

        if (dragObjectController == null)
            return;

        if (_currentState == StageState.Dragging)
            return;

        if (_flowRoutine != null)
        {
            StopCoroutine(_flowRoutine);
            _flowRoutine = null;
        }

        dragObjectController.EnableDrag(false);
        dragObjectController.SetVisible(true);
        dragObjectController.SetSprite(lipstickSprite);

        if (defaultDragPoint != null)
            dragObjectController.DragRectTransform.position = defaultDragPoint.position;

        _flowRoutine = StartCoroutine(LipstickFlowRoutine());
    }

    private void OnLipstickClicked()
    {
        if (_currentState != StageState.Idle)
            return;

        if (dragObjectController == null)
            return;

        dragObjectController.SetVisible(true);
        dragObjectController.SetSprite(lipstickSprite);

        if (defaultDragPoint != null)
            dragObjectController.DragRectTransform.position = defaultDragPoint.position;

        if (_flowRoutine != null)
            StopCoroutine(_flowRoutine);

        _flowRoutine = StartCoroutine(LipstickFlowRoutine());
    }

    private IEnumerator LipstickFlowRoutine()
    {
        _currentState = StageState.TakingItem;

        dragObjectController.EnableDrag(false);

        if (takeLipstickPoint != null)
            yield return dragObjectController.MoveToPoint(takeLipstickPoint);

        _currentState = StageState.MovingToFaceStart;

        if (lipsStartPoint != null)
            yield return dragObjectController.MoveToPoint(lipsStartPoint);

        _currentState = StageState.Dragging;
        dragObjectController.EnableDrag(true);

        _flowRoutine = null;
    }

    private void OnDragEnded()
    {
        if (_currentState != StageState.Dragging)
            return;

        if (IsDroppedOnFace())
            StartCoroutine(ApplyLipstickRoutine());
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

    private IEnumerator ApplyLipstickRoutine()
    {
        _currentState = StageState.Applying;
        dragObjectController.EnableDrag(false);

        RectTransform lipstick = dragObjectController.DragRectTransform;
        Vector3 start = lipstick.position;
        Vector3 left = start + new Vector3(-16f, -6f, 0f);
        Vector3 right = start + new Vector3(16f, 6f, 0f);

        yield return LerpMove(lipstick, start, left, 0.08f);
        yield return LerpMove(lipstick, left, right, 0.08f);
        yield return LerpMove(lipstick, right, start, 0.08f);

        yield return new WaitForSeconds(applyDelay);

        if (lipsImage != null)
        {
            Color c = _hasSelectedColor ? _selectedColor : new Color(0.9f, 0.25f, 0.45f, 1f);
            c.a = appliedAlpha;
            lipsImage.color = c;
            lipsImage.enabled = true;
        }

        _currentState = StageState.ReturningItem;

        if (lipstickReturnPoint != null)
            yield return dragObjectController.MoveToPoint(lipstickReturnPoint);

        if (defaultDragPoint != null)
            yield return dragObjectController.MoveToPoint(defaultDragPoint);

        dragObjectController.SetVisible(false);
        _currentState = StageState.Idle;
    }

    private IEnumerator ReturnToStartRoutine()
    {
        dragObjectController.EnableDrag(false);

        if (lipsStartPoint != null)
            yield return dragObjectController.MoveToPoint(lipsStartPoint);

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