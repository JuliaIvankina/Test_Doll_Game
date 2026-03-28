using System;
using UnityEngine;
using UnityEngine.UI;

public class LipstickColorButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image tipTintImage;
    [SerializeField] private Color selectedColor = Color.white;

    public event Action<Color, Image> Clicked;

    private void Reset()
    {
        if (button == null)
            button = GetComponentInChildren<Button>();
    }

    private void Awake()
    {
        if (button == null)
            button = GetComponentInChildren<Button>();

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
        Clicked?.Invoke(selectedColor, tipTintImage);
    }
}