using System.Collections;
using UnityEngine;

public class CreamStageController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CreamItem creamItem;
    [SerializeField] private DragObjectController dragObjectController;
    [SerializeField] private FaceZone faceZone;
    [SerializeField] private AcneFaceView acneFaceView;

    [Header("Points")]
    [SerializeField] private RectTransform defaultDragPoint;
    [SerializeField] private RectTransform takeCreamPoint;
    [SerializeField] private RectTransform faceStartPoint;
    [SerializeField] private RectTransform creamReturnPoint;

    [Header("Visual")]
    [SerializeField] private Sprite creamSprite;

    [Header("Timing")]
    [SerializeField] private float applyDelay = 0.5f;

    private StageState _currentState = StageState.Idle;

    private void Awake()
    {
        if (creamItem != null)
            creamItem.Clicked += OnCreamClicked;

        if (dragObjectController != null)
        {
            dragObjectController.SubscribeToDragEnd(OnDragEnded);
            dragObjectController.EnableDrag(false);
        }
    }

    private void Start()
    {
        if (acneFaceView != null)
            acneFaceView.ShowAcne();

        if (dragObjectController != null)
        {
            dragObjectController.SetVisible(false);
            dragObjectController.EnableDrag(false);
        }

        if (dragObjectController != null && defaultDragPoint != null)
            dragObjectController.DragRectTransform.position = defaultDragPoint.position;
    }

    private void OnDestroy()
    {
        if (creamItem != null)
            creamItem.Clicked -= OnCreamClicked;

        if (dragObjectController != null)
            dragObjectController.UnsubscribeFromDragEnd(OnDragEnded);
    }

    private void OnCreamClicked()
    {
        if (_currentState != StageState.Idle)
            return;

        if (dragObjectController != null)
        {
            dragObjectController.SetVisible(true);
            dragObjectController.SetSprite(creamSprite);

            if (defaultDragPoint != null)
                dragObjectController.DragRectTransform.position = defaultDragPoint.position;
        }

        StartCoroutine(CreamFlowRoutine());
    }

    private IEnumerator CreamFlowRoutine()
    {
        _currentState = StageState.TakingItem;

        if (dragObjectController == null)
            yield break;

        dragObjectController.EnableDrag(false);

        if (takeCreamPoint != null)
            yield return dragObjectController.MoveToPoint(takeCreamPoint);

        _currentState = StageState.MovingToFaceStart;

        if (faceStartPoint != null)
            yield return dragObjectController.MoveToPoint(faceStartPoint);

        _currentState = StageState.Dragging;
        dragObjectController.EnableDrag(true);
    }

    private void OnDragEnded()
    {
        if (_currentState != StageState.Dragging)
            return;

        if (faceZone != null && faceZone.IsPointerInside)
            StartCoroutine(ApplyCreamRoutine());
        else
            StartCoroutine(ReturnToFaceStartRoutine());
    }

    private IEnumerator ApplyCreamRoutine()
    {
        _currentState = StageState.Applying;

        if (dragObjectController != null)
            dragObjectController.EnableDrag(false);

        yield return new WaitForSeconds(applyDelay);

        if (acneFaceView != null)
            acneFaceView.HideAcne();

        _currentState = StageState.ReturningItem;

        if (dragObjectController != null)
        {
            if (creamReturnPoint != null)
                yield return dragObjectController.MoveToPoint(creamReturnPoint);

            if (defaultDragPoint != null)
                yield return dragObjectController.MoveToPoint(defaultDragPoint);

            dragObjectController.SetVisible(false);
        }

        _currentState = StageState.Idle;
    }

    private IEnumerator ReturnToFaceStartRoutine()
    {
        if (dragObjectController == null)
            yield break;

        dragObjectController.EnableDrag(false);

        if (faceStartPoint != null)
            yield return dragObjectController.MoveToPoint(faceStartPoint);

        _currentState = StageState.Dragging;
        dragObjectController.EnableDrag(true);
    }
}