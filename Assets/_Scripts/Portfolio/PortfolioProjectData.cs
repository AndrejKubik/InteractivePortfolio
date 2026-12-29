using System.Collections.Generic;
using Snek.Utilities;
using UnityEngine;

[UseSnekInspector]
[CreateAssetMenu(fileName = "NewPortfolioProjectData", menuName = "Interactive Portfolio/Portfolio Project Data")]
public class PortfolioProjectData : SnekScriptableObject
{
    public string ProjectName = string.Empty;

    [Space]
    public Sprite Thumbnail;
    public Vector2 SmallButtonThumbnailTextureOffset = Vector2.zero;

    [Space]
    public PortfolioProjectDevelopmentState DevelopmentState = PortfolioProjectDevelopmentState.Prototype;

    [Space]
    public List<PortfolioProjectStorePageLink> StorePageLinks = new();

    [Space]
    public List<string> SmallButtonTags = new();
    public List<string> BigButtonTags = new();
    public List<string> OverviewTags = new();

    [Space]
    [TextArea]
    public string VideoDemoUrl = string.Empty;

    [Space]
    public Material VideoPreviewMaterial;

    [TextArea]
    public string YoutubeDemoUrl = string.Empty;

    [Space]
    [TextArea(1, 10)]
    public string ShortDescription = string.Empty;

    [Space]
    [TextArea(1, 10)]
    public string Description = string.Empty;

    [Space]
    public List<PortfolioProjectDevelopmentHighlight> DevelopmentHighlights;
}
