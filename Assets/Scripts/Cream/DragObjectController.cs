using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DragObjectController : MonoBehaviour
{
    [SerializeField] private RectTransform dragRectTransform;
    [SerializeField] private DragObjectHandler dragHandler;
    [SerializeField] private Image dragImage;
    [SerializeField] private float moveDuration = 0.35f;
    [SerializeField] private Image ToolPreview_Lipstick;
    

    public RectTransform DragRectTransform => dragRectTransform;

    public void SetSprite(Sprite sprite)
    {
        if (dragImage != null)
        {
            dragImage.sprite = ToolPreview_Lipstick.sprite;
        }
    }

    public void SetVisible(bool value)
    {
        gameObject.SetActive(value);
    }

    public void EnableDrag(bool value)
    {
        if (dragHandler != null)
        {
            dragHandler.SetDragEnabled(value);
        }
    }

    public void SubscribeToDragEnd(Action callback)
    {
        if (dragHandler != null)
        {
            dragHandler.DragEnded += callback;
        }
    }

    public void UnsubscribeFromDragEnd(Action callback)
    {
        if (dragHandler != null)
        {
            dragHandler.DragEnded -= callback;
        }
    }

    public IEnumerator MoveToPoint(RectTransform point)
    {
        if (dragRectTransform == null || point == null)
            yield break;

        Vector3 start = dragRectTransform.position;
        Vector3 target = point.position;
        float time = 0f;

        while (time < moveDuration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / moveDuration);
            dragRectTransform.position = Vector3.Lerp(start, target, t);
            yield return null;
        }

        dragRectTransform.position = target;
    }
}
