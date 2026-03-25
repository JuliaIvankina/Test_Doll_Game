using UnityEngine;

public class AcneFaceView : MonoBehaviour
{
    [SerializeField] private GameObject acneOverlay;

    public void ShowAcne()
    {
        if (acneOverlay != null)
        {
            acneOverlay.SetActive(true);
        }
    }

    public void HideAcne()
    {
        if (acneOverlay != null)
        {
            acneOverlay.SetActive(false);
        }
    }
}
