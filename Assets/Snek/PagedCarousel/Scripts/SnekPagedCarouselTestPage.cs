using Snek.Utilities;
using UnityEngine;

[UseSnekInspector]
[RequireComponent(typeof(RectTransform))]
public class SnekPagedCarouselTestPage : SnekMonoBehaviour, ISnekPagedCarouselPage
{
    public GameObject GetGameObject()
    {
        return gameObject;
    }

    public RectTransform GetRectTransform()
    {
        return transform as RectTransform;
    }
}
