using System.Collections.Generic;
using Snek.Utilities;
using UnityEngine;

[UseSnekInspector]
[CreateAssetMenu(fileName = "NewPortfolioProjectData", menuName = "Interactive Portfolio/Portfolio Project Data")]
public class PortfolioProjectData : SnekScriptableObject
{
    public string ProjectName = string.Empty;

    [Space(10f)]
    public Sprite Thumbnail;
    public Vector2 SmallButtonThumbnailTextureOffset = Vector2.zero;

    [Space(10f)]
    public PortfolioProjectDevelopmentState DevelopmentState = PortfolioProjectDevelopmentState.Prototype;

    [Space(10f)]
    public List<PortfolioProjectStorePageLink> StorePageLinks = new();

    [Space(10f)]
    public List<string> SmallButtonTags = new();
    public List<string> BigButtonTags = new();
    public List<string> OverviewTags = new();

    [Space(10f)]
    [TextArea]
    public string VideoDemoUrl = string.Empty;

    [TextArea]
    public string YoutubeDemoUrl = string.Empty;

    [Space(10f)]
    [TextArea(1, 10)]
    public string ShortDescription = string.Empty;

    [Space(10f)]
    [TextArea(1, 10)]
    public string Description = string.Empty;

    [Space(10f)]
    public List<PortfolioProjectDevelopmentHighlight> DevelopmentHighlights;
}
