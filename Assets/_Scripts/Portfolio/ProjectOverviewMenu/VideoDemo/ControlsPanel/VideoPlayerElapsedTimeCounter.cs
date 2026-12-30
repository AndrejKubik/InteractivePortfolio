using Snek.Utilities;
using TMPro;
using UnityEngine;

[UseSnekInspector]
public class VideoPlayerElapsedTimeCounter : SnekMonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _elapsedTimeLabel;
    [SerializeField] private TextMeshProUGUI _totalVideoLengthLabel;

    protected override void Validate()
    {
        ValidateEssentialComponent(_elapsedTimeLabel, nameof(_elapsedTimeLabel));
        ValidateEssentialComponent(_totalVideoLengthLabel, nameof(_totalVideoLengthLabel));
    }

    public void SetTotalVideoLength(float time)
    {
        _totalVideoLengthLabel.SetText(GetFormattedTimeText(time));
    }

    public void SetElapsedTIme(float time)
    {
        _elapsedTimeLabel.SetText(GetFormattedTimeText(time));
    }

    private string GetFormattedTimeText(float rawTime)
    {
        int totalSeconds = Mathf.FloorToInt(rawTime);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        return $"{minutes:00}:{seconds:00}";
    }
}
