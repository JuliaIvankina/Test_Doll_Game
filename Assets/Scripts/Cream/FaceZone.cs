using UnityEngine;
using UnityEngine.EventSystems;

public class FaceZone : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private bool _isPointerInside;

    public bool IsPointerInside => _isPointerInside;

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isPointerInside = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isPointerInside = false;
    }
}
