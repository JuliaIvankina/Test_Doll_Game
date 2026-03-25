using System;
using UnityEngine;
using UnityEngine.UI;

public class EyeshadowColorButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image colorSourceImage;

    public event Action<Color> Clicked;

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
        if (colorSourceImage != null)
        {
            Clicked?.Invoke(colorSourceImage.color);
        }
    }
}