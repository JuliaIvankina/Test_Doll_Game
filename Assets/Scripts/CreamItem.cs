using System;
using UnityEngine;
using UnityEngine.UI;

public class CreamItem : MonoBehaviour
{
    [SerializeField] private Button button;

    public event Action Clicked;

    private void Awake()
    {
        if (button != null)
        {
            button.onClick.AddListener(OnClicked);
        }
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnClicked);
        }
    }

    private void OnClicked()
    {
        Clicked?.Invoke();
    }
}
