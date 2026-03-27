using System;
using UnityEngine;
using UnityEngine.UI;

public class LipstickColorButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Color selectedColor = Color.white;
    [SerializeField] private Image baseLipstick;

    private Sprite currentSprite;

    public event Action<Color> Clicked;

    private void Reset()
    {
        if (button == null)
            button = GetComponent<Button>();
    }

    private void Awake()
    {
        currentSprite = GetComponent<Image>().sprite;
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
        Debug.Log($"[LipstickColorButton] Clicked color: {selectedColor}", this);
        Clicked?.Invoke(selectedColor);
        baseLipstick.sprite = currentSprite;
    }
}
