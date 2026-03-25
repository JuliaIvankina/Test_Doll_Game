using System;
using UnityEngine;
using UnityEngine.UI;

public class EyeshadowColorButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Color selectedColor = Color.white;

    public event Action<Color> Clicked;

    private void Reset()
    {
        if (button == null)
            button = GetComponent<Button>();
    }

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (button != null)
            button.onClick.AddListener(OnClicked);
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(OnClicked);
    }

    private void OnClicked()
    {
        Debug.Log($"[EyeshadowColorButton] Clicked color: {selectedColor}", this);
        Clicked?.Invoke(selectedColor);
    }
}