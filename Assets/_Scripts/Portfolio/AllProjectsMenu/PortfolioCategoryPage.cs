using Snek.Utilities;
using UnityEngine;
using UnityEngine.UI;

[UseSnekInspector]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(HorizontalLayoutGroup))]
public class PortfolioCategoryPage : SnekPagedCarouselPage, ISnekInitializableManual
{
    private RectTransform _rectTransform;
    private HorizontalLayoutGroup _horizontalLayoutGroup;

    protected override void OnInitialize()
    {
        GetEssentialComponent(out _rectTransform);
        GetEssentialComponent(out _horizontalLayoutGroup);
    }

    public float GetTotalAvailableWidth()
    {
        return _rectTransform.rect.width - _horizontalLayoutGroup.padding.left - _horizontalLayoutGroup.padding.right;
    }

    public float GetElementSpacing()
    {
        return _horizontalLayoutGroup.spacing;
    }
}
