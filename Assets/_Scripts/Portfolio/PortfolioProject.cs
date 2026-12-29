using System.Collections.Generic;
using Snek.Utilities;
using UnityEngine;

public class PortfolioProject
{
    private const string ProxyDemoVideosBaseUrl = "https://interactive-portfolio.andrejkk97.workers.dev/";
    private const string DemoVideosBaseUrl = "https://github.com/AndrejKubik/InteractivePortfolio/releases/download/demo-videos/";

    private readonly string _projectName = string.Empty;
    private readonly Sprite _thumbnail;
    private readonly Vector2 _smallButtonThumbnailTextureOffset = Vector2.zero;
    private readonly PortfolioProjectDevelopmentState _developmentState = PortfolioProjectDevelopmentState.Prototype;
    private readonly List<PortfolioProjectStorePageLink> _storePageLinks = new();
    private readonly List<string> _smallButtonTags = new();
    private readonly List<string> _bigButtonTags = new();
    private readonly List<string> _overviewTags = new();
    private readonly string _videoDemoUrl = string.Empty;
    private readonly Material _videoPreviewMaterial;
    private readonly string _youtubeDemoUrl = string.Empty;
    private readonly string _shortDescription = string.Empty;
    private readonly string _description = string.Empty;
    private readonly List<PortfolioProjectDevelopmentHighlight> _developmentHighlights = new();

    public PortfolioProject(PortfolioProjectData data)
    {
        _projectName = data.ProjectName;
        _thumbnail = data.Thumbnail;
        _developmentState = data.DevelopmentState;
        _storePageLinks = data.StorePageLinks;
        _smallButtonTags = data.SmallButtonTags;
        _bigButtonTags = data.BigButtonTags;
        _overviewTags = data.OverviewTags;
        _videoDemoUrl = data.VideoDemoUrl;
        _videoPreviewMaterial = data.VideoPreviewMaterial;
        _youtubeDemoUrl = data.YoutubeDemoUrl;
        _shortDescription = data.ShortDescription;
        _description = data.Description;
        _developmentHighlights = data.DevelopmentHighlights;
        _smallButtonThumbnailTextureOffset = data.SmallButtonThumbnailTextureOffset;
    }

    public bool IsDataValid()
    {
        bool isDataValid = true;

        if (string.IsNullOrEmpty(_projectName))
            FailValidation("Project data name not assigned.", out isDataValid);

        if (_thumbnail == null)
            FailValidation("Project data thumbnail not assigned.", out isDataValid);

        if (string.IsNullOrWhiteSpace(_videoDemoUrl))
            FailValidation("Project data video demo link not assigned.", out isDataValid);
        else if (!_videoDemoUrl.StartsWith(DemoVideosBaseUrl))
            FailValidation("Project data video demo link is invalid.", out isDataValid);

        if (_videoPreviewMaterial == null)
            FailValidation("Project data video preview material not assigned.", out isDataValid);

        if (string.IsNullOrWhiteSpace(_youtubeDemoUrl))
            FailValidation("Project data YouTube demo link not assigned.", out isDataValid);

        if (string.IsNullOrEmpty(_shortDescription))
            FailValidation("Project data short description text not assigned.", out isDataValid);

        if (string.IsNullOrEmpty(_description))
            FailValidation("Project data description text not assigned.", out isDataValid);

        if (!IsEveryStorePageLinkValid())
            FailValidation("Invalid store page links found inside project data.", out isDataValid);

        if (!IsEveryDevelopmentHighlightValid())
            FailValidation("Empty development highlights found inside project data.", out isDataValid);

        return isDataValid;
    }

    private bool IsEveryStorePageLinkValid()
    {
        foreach (PortfolioProjectStorePageLink storeData in _storePageLinks)
            if (string.IsNullOrWhiteSpace(storeData.URL))
                return false;

        return true;
    }

    private bool IsEveryDevelopmentHighlightValid()
    {
        foreach (PortfolioProjectDevelopmentHighlight highlight in _developmentHighlights)
            if (string.IsNullOrEmpty(highlight.Text))
                return false;

        return true;
    }

    private void FailValidation(string message, out bool isDataValid)
    {
        Debug.LogError(message);

        isDataValid = false;
    }

    public string GetProjectName()
    {
        return _projectName;
    }

    public Sprite GetThumbnail()
    {
        return _thumbnail;
    }

    public Vector2 GetSmallButtonThumbnailTextureOffset()
    {
        return _smallButtonThumbnailTextureOffset;
    }

    public PortfolioProjectDevelopmentState GetDevelopmentState()
    {
        return _developmentState;
    }

    public List<string> GetSmallButtonTags()
    {
        return _smallButtonTags;
    }

    public List<string> GetBigButtonTags()
    {
        return _bigButtonTags;
    }

    public List<string> GetOverviewTags()
    {
        return _overviewTags;
    }

    public string GetVideoDemoUrl()
    {
        string fileName = _videoDemoUrl.Replace(DemoVideosBaseUrl, string.Empty);

        return ProxyDemoVideosBaseUrl + fileName;
    }

    public Material GetVideoPreviewMaterial()
    {
        return _videoPreviewMaterial;
    }

    public string GetYoutubeDemoUrl()
    {
        return _youtubeDemoUrl;
    }

    public string GetShortDescriptionText()
    {
        return _shortDescription;
    }

    public string GetDescriptionText()
    {
        return _description;
    }

    public string GetDevelopmentHighlights()
    {
        string finalText = string.Empty;

        foreach (PortfolioProjectDevelopmentHighlight highlight in _developmentHighlights)
        {
            if (!string.IsNullOrEmpty(finalText))
                finalText += "\n\n";

            finalText += $"- {highlight.Text}";
        }

        return finalText + "\n";
    }

    public bool IsPublishedOnStore(PublishingStore targetStore, out string storePageURL)
    {
        storePageURL = string.Empty;

        int elementIndex = _storePageLinks.FindIndex(isLinkForTargetStore);

        storePageURL = elementIndex != -1 ?
            _storePageLinks[elementIndex].URL : string.Empty;

        return elementIndex != -1;

        bool isLinkForTargetStore(PortfolioProjectStorePageLink link)
        {
            return link.Store == targetStore;
        }
    }
}
