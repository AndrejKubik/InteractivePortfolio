using Snek.Utilities;
using UnityEngine;

[UseSnekInspector]
[RequireComponent(typeof(RectTransform))]
public class SnekPagedCarouselTestPage : SnekMonoBehaviour, ISnekPagedCarouselPage
{
    private RectTransform _rectTransform;

    protected override void OnInitialize()
    {
        GetEssentialComponent(out _rectTransform);
    }

    public GameObject GetGameObject()
    {
        return gameObject;
    }

    public RectTransform GetRectTransform()
    {
        return _rectTransform;
    }
}
