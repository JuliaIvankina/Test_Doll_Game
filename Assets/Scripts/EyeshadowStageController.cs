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

    [Header("Points")]
    [SerializeField] private RectTransform defaultDragPoint;
    [SerializeField] private RectTransform paletteTouchPoint;
    [SerializeField] private RectTransform eyeshadowStartPoint;
    [SerializeField] private RectTransform returnPoint;

    [Header("Visual")]
    [SerializeField] private Sprite brushSprite;
    [SerializeField] private Image brushTipTint;

    [Header("Timing")]
    [SerializeField] private float applyDelay = 0.5f;

    private StageState _currentState = StageState.Idle;
    private Color _selectedColor = Color.white;
    private bool _hasSelectedColor;

    private void Awake()
    {
        if (colorButtons != null)
        {
            foreach (var button in colorButtons)
            {
                if (button != null)
                    button.Clicked += SelectColor;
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
        if (eyeshadowView != null)
            eyeshadowView.Hide();

        if (dragObjectController != null)
        {
            dragObjectController.SetVisible(false);
            dragObjectController.EnableDrag(false);
        }

        if (dragObjectController != null && defaultDragPoint != null)
            dragObjectController.DragRectTransform.position = defaultDragPoint.position;

        if (brushTipTint != null)
            brushTipTint.enabled = false;
    }

    private void OnDestroy()
    {
        if (colorButtons != null)
        {
            foreach (var button in colorButtons)
            {
                if (button != null)
                    button.Clicked -= SelectColor;
            }
        }

        if (dragObjectController != null)
            dragObjectController.UnsubscribeFromDragEnd(OnDragEnded);
    }

    public void SelectColor(Color color)
    {
        if (_currentState != StageState.Idle)
            return;

        _selectedColor = color;
        _hasSelectedColor = true;

        if (dragObjectController != null)
        {
            dragObjectController.SetVisible(true);
            dragObjectController.SetSprite(brushSprite);

            if (defaultDragPoint != null)
                dragObjectController.DragRectTransform.position = defaultDragPoint.position;
        }

        if (brushTipTint != null)
        {
            brushTipTint.enabled = true;

            Color tint = color;
            tint.a = 1f;
            brushTipTint.color = tint;
        }

        StartCoroutine(EyeshadowFlowRoutine());
    }

    private IEnumerator EyeshadowFlowRoutine()
    {
        _currentState = StageState.TakingItem;

        if (dragObjectController == null)
            yield break;

        dragObjectController.EnableDrag(false);

        if (paletteTouchPoint != null)
            yield return dragObjectController.MoveToPoint(paletteTouchPoint);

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
            StartCoroutine(ApplyEyeshadowRoutine());
        else
            StartCoroutine(ReturnToFaceStartRoutine());
    }

    private IEnumerator ApplyEyeshadowRoutine()
    {
        _currentState = StageState.Applying;

        if (dragObjectController != null)
            dragObjectController.EnableDrag(false);

        yield return new WaitForSeconds(applyDelay);

        if (_hasSelectedColor && eyeshadowView != null)
        {
            eyeshadowView.SetColor(_selectedColor);
            eyeshadowView.Show();
        }

        _currentState = StageState.ReturningItem;

        if (dragObjectController != null)
        {
            if (returnPoint != null)
                yield return dragObjectController.MoveToPoint(returnPoint);

            if (defaultDragPoint != null)
                yield return dragObjectController.MoveToPoint(defaultDragPoint);

            dragObjectController.SetVisible(false);
        }

        if (brushTipTint != null)
            brushTipTint.enabled = false;

        _currentState = StageState.Idle;
    }

    private IEnumerator ReturnToFaceStartRoutine()
    {
        if (dragObjectController == null)
            yield break;

        dragObjectController.EnableDrag(false);

        if (eyeshadowStartPoint != null)
            yield return dragObjectController.MoveToPoint(eyeshadowStartPoint);

        _currentState = StageState.Dragging;
        dragObjectController.EnableDrag(true);
    }
}      