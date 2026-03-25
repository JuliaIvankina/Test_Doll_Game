using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragObjectHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private RectTransform dragRectTransform;
    [SerializeField] private Canvas canvas;

    private bool _canDrag;

    public event Action DragEnded;

    public void SetDragEnabled(bool value)
    {
        _canDrag = value;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!_canDrag)
            return;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!_canDrag || dragRectTransform == null || canvas == null)
            return;

        dragRectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!_canDrag)
            return;

        DragEnded?.Invoke();
    }
}
