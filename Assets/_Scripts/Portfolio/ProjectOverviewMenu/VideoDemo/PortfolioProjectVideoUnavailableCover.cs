using Snek.Utilities;
using UnityEngine;

[UseSnekInspector]
public class PortfolioProjectVideoUnavailableCover : SnekMonoBehaviour, ISnekInitializableWithData<PortfolioProjectVideoUnavailableCover.Data>
{
    public readonly struct Data
    {
        public readonly string YoutubeUrl;

        public Data(string youtubeURL)
        {
            YoutubeUrl = youtubeURL;
        }
    }
    
    [SerializeField] private OpenURLButton _watchOnYoutubeButton;

    private string _youtubeUrl;

    public void PrepareInitializationData(Data data)
    {
        _youtubeUrl = data.YoutubeUrl;
    }

    protected override void Validate()
    {
        ValidateEssentialComponent(_watchOnYoutubeButton, nameof(_watchOnYoutubeButton));

        if (string.IsNullOrWhiteSpace(_youtubeUrl))
            FailValidation("No youtube link provided.");
    }

    protected override void OnInitializationSuccess()
    {
        _watchOnYoutubeButton.Initialize(new OpenURLButton.Data(_youtubeUrl));
    }
}
