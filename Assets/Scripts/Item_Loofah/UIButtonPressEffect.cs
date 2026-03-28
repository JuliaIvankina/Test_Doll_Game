using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonPressEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private RectTransform target;
    [SerializeField] private Vector3 pressedScale = new Vector3(0.9f, 0.9f, 1f);

    private Vector3 _defaultScale;

    private void Awake()
    {
        if (target == null)
            target = transform as RectTransform;

        if (target != null)
            _defaultScale = target.localScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (target != null)
            target.localScale = pressedScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (target != null)
            target.localScale = _defaultScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (target != null)
            target.localScale = _defaultScale;
    }
}