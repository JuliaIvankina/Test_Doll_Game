using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EyeshadowStageController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DragObjectController dragObjectController;
    [SerializeField] private FaceZone faceZone;
    [SerializeField] private EyeshadowView eyeshadowView;
    [SerializeField] private Image brushTipTint;

    [Header("Points")]
    [SerializeField] private RectTransform defaultDragPoint;
    [SerializeField] private RectTransform paletteTouchPoint;
    [SerializeField] private RectTransform eyeshadowStartPoint;
    [SerializeField] private RectTransform returnPoint;

    [Header("Visual")]
    [SerializeField] private Sprite eyeshadowBrushSprite;

    [Header("Timing")]
    [SerializeField] private float applyDelay = 0.25f;

    private Color _selectedColor = Color.white;
    private bool _hasSelectedColor;
    private StageState _currentState = StageState.Idle;

    private void Awake()
    {
        if (dragObjectController != null)
        {
            dragObjectController.SubscribeToDragEnd(OnDragEnded);
            dragObjectController.EnableDrag(false);
        }
    }

    private void Start()
    {
        if (eyeshadowView != null)
        {
            eyeshadowView.Hide();
        }

        if (brushTipTint != null)
        {
            brushTipTint.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (dragObjectController != null)
        {
            dragObjectController.UnsubscribeFromDragEnd(OnDragEnded);
        }
    }

    public void SelectColor(Color color)
    {
        if (_currentState != StageState.Idle && _currentState != StageState.Completed)
            return;

        _selectedColor = color;
        _hasSelectedColor = true;

        StartCoroutine(EyeshadowFlowRoutine());
    }

    private IEnumerator EyeshadowFlowRoutine()
    {
        _currentState = StageState.TakingItem;
        dragObjectController.EnableDrag(false);

        if (dragObjectController != null)
        {
            dragObjectController.SetVisible(true);
            dragObjectController.SetSprite(eyeshadowBrushSprite);
        }

        yield return dragObjectController.MoveToPoint(paletteTouchPoint);

        if (brushTipTint != null)
        {
            brushTipTint.gameObject.SetActive(true);
            brushTipTint.color = _selectedColor;
        }

        _currentState = StageState.MovingToFaceStart;
        yield return dragObjectController.MoveToPoint(eyeshadowStartPoint);

        _currentState = StageState.Dragging;
        dragObjectController.EnableDrag(true);
    }

    private void OnDragEnded()
    {
        if (_currentState != StageState.Dragging)
            return;

        if (faceZone != null && faceZone.IsPointerInside)
        {
            StartCoroutine(ApplyEyeshadowRoutine());
        }
        else
        {
            StartCoroutine(ReturnToEyeshadowStartRoutine());
        }
    }

    private IEnumerator ApplyEyeshadowRoutine()
    {
        _currentState = StageState.Applying;
        dragObjectController.EnableDrag(false);

        yield return new WaitForSeconds(applyDelay);

        if (eyeshadowView != null && _hasSelectedColor)
        {
            eyeshadowView.SetColor(_selectedColor);
            eyeshadowView.Show();
        }

        _currentState = StageState.ReturningItem;

        yield return dragObjectController.MoveToPoint(returnPoint);
        yield return dragObjectController.MoveToPoint(defaultDragPoint);

        _currentState = StageState.Completed;
    }

    private IEnumerator ReturnToEyeshadowStartRoutine()
    {
        dragObjectController.EnableDrag(false);
        yield return dragObjectController.MoveToPoint(eyeshadowStartPoint);
        _currentState = StageState.Dragging;
        dragObjectController.EnableDrag(true);
    }
}
