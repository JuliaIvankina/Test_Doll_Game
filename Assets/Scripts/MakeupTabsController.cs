using UnityEngine;
using UnityEngine.UI;

public class MakeupTabsController : MonoBehaviour
{
    [Header("Content")]
    [SerializeField] private GameObject creamContent;
    [SerializeField] private GameObject blushContent;
    [SerializeField] private GameObject lipstickContent;
    [SerializeField] private GameObject eyeshadowContent;

    [Header("Tab Images")]
    [SerializeField] private Image creamTabImage;
    [SerializeField] private Image blushTabImage;
    [SerializeField] private Image lipstickTabImage;
    [SerializeField] private Image eyeshadowTabImage;

    [Header("Tab Sprites")]
    [SerializeField] private Sprite creamActiveSprite;
    [SerializeField] private Sprite creamInactiveSprite;

    [SerializeField] private Sprite blushActiveSprite;
    [SerializeField] private Sprite blushInactiveSprite;

    [SerializeField] private Sprite lipstickActiveSprite;
    [SerializeField] private Sprite lipstickInactiveSprite;

    [SerializeField] private Sprite eyeshadowActiveSprite;
    [SerializeField] private Sprite eyeshadowInactiveSprite;

    private void Start()
    {
        SelectBlush();
    }

    public void SelectCream()
    {
        ShowOnly(creamContent);
        UpdateTabSprites(TabType.Cream);
    }

    public void SelectBlush()
    {
        ShowOnly(blushContent);
        UpdateTabSprites(TabType.Blush);
    }

    public void SelectLipstick()
    {
        ShowOnly(lipstickContent);
        UpdateTabSprites(TabType.Lipstick);
    }

    public void SelectEyeshadow()
    {
        ShowOnly(eyeshadowContent);
        UpdateTabSprites(TabType.Eyeshadow);
    }

    private void ShowOnly(GameObject target)
    {
        if (creamContent != null) creamContent.SetActive(target == creamContent);
        if (blushContent != null) blushContent.SetActive(target == blushContent);
        if (lipstickContent != null) lipstickContent.SetActive(target == lipstickContent);
        if (eyeshadowContent != null) eyeshadowContent.SetActive(target == eyeshadowContent);
    }

    private void UpdateTabSprites(TabType activeTab)
    {
        if (creamTabImage != null)
            creamTabImage.sprite = activeTab == TabType.Cream ? creamActiveSprite : creamInactiveSprite;

        if (blushTabImage != null)
            blushTabImage.sprite = activeTab == TabType.Blush ? blushActiveSprite : blushInactiveSprite;

        if (lipstickTabImage != null)
            lipstickTabImage.sprite = activeTab == TabType.Lipstick ? lipstickActiveSprite : lipstickInactiveSprite;

        if (eyeshadowTabImage != null)
            eyeshadowTabImage.sprite = activeTab == TabType.Eyeshadow ? eyeshadowActiveSprite : eyeshadowInactiveSprite;
    }

    private enum TabType
    {
        Cream,
        Blush,
        Lipstick,
        Eyeshadow
    }
}