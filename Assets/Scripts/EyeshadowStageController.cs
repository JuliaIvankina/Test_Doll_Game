using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EyeshadowStageController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DragObjectController dragObjectController;
    [SerializeField] private FaceZone faceZone;
    [SerializeField] private EyeshadowView eyeshadowView;
    [SerializeField] private EyeshadowColorButton[] colorButtons;

    [Header("Preview")]
    [SerializeField] private Image toolPreviewEyeshadow;

    [Header("Points")]
    [SerializeField] private RectTransform defaultDragPoint;
    [SerializeField] private RectTransform paletteTouchPoint;
    [SerializeField] private RectTransform eyeshadowStartPoint;
    [SerializeField] private RectTransform returnPoint;

    [Header("Visual")]
    [SerializeField] private Sprite brushSprite;
    [SerializeField] private Image brushTipTint;

    [Header("Timing")]
    [SerializeField] private float paletteTouchDelay = 0.3f;
    [SerializeField] private float applyDelay = 0.2f;

    private StageState _currentState = StageState.Idle;
    private Color _selectedColor = Color.white;
    private bool _hasColor;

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

        if (eyeshadowView != null)
            eyeshadowView.Hide();

        if (brushTipTint != null)
            brushTipTint.enabled = false;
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
        Debug.Log($"[EyeshadowStageController] SelectColor: {color}", this);

        if (_currentState == StageState.Applying || _currentState == StageState.ReturningItem)
            return;

        _selectedColor = color;
        _hasColor = true;

        if (toolPreviewEyeshadow != null)
        {
            Color previewColor = _selectedColor;
            previewColor.a = 1f;
            toolPreviewEyeshadow.color = previewColor;
        }

        if (brushTipTint != null)
        {
            brushTipTint.enabled = true;

            Color tint = _selectedColor;
            tint.a = 1f;
            brushTipTint.color = tint;
        }

        // Если кисть уже в руках — только меняем цвет кончика и превью
        if (_currentState == StageState.Dragging)
            return;

        if (dragObjectController == null)
            return;

        dragObjectController.SetVisible(true);
        dragObjectController.SetSprite(brushSprite);

        if (defaultDragPoint != null)
            dragObjectController.DragRectTransform.position = defaultDragPoint.position;

        StartCoroutine(EyeshadowFlowRoutine());
    }

    private IEnumerator EyeshadowFlowRoutine()
    {
        _currentState = StageState.TakingItem;
        dragObjectController.EnableDrag(false);

        if (paletteTouchPoint != null)
            yield return dragObjectController.MoveToPoint(paletteTouchPoint);

        yield return new WaitForSeconds(paletteTouchDelay);

        _currentState = StageState.MovingToFaceStart;

        if (eyeshadowStartPoint != null)
            yield return dragObjectController.MoveToPoint(eyeshadowStartPoint);

        _currentState = StageState.Dragging;
        dragObjectController.EnableDrag(true);
    }

    private void OnDragEnded()
    {
        if (_currentState != StageState.Dragging)
            return;

        if (faceZone != null && faceZone.IsPointerInside)
            StartCoroutine(ApplyRoutine());
        else
            StartCoroutine(ReturnToStartRoutine());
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

        if (_hasColor && eyeshadowView != null)
        {
            Debug.Log($"[EyeshadowStageController] Applying eyeshadow color: {_selectedColor}", this);
            eyeshadowView.SetColor(_selectedColor);
            eyeshadowView.Show();
        }
        else
        {
            Debug.LogError("[EyeshadowStageController] eyeshadowView is null or _hasColor is false", this);
        }

        _currentState = StageState.ReturningItem;

        if (returnPoint != null)
            yield return dragObjectController.MoveToPoint(returnPoint);

        if (defaultDragPoint != null)
            yield return dragObjectController.MoveToPoint(defaultDragPoint);

        dragObjectController.SetVisible(false);

        if (brushTipTint != null)
            brushTipTint.enabled = false;

        _currentState = StageState.Idle;
    }

    private IEnumerator ReturnToStartRoutine()
    {
        dragObjectController.EnableDrag(false);

        if (eyeshadowStartPoint != null)
            yield return dragObjectController.MoveToPoint(eyeshadowStartPoint);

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