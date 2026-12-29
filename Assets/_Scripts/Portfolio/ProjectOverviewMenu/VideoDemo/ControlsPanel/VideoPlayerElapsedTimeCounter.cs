using Snek.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[UseSnekInspector]
public class VideoPlayerElapsedTimeCounter : SnekMonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _label;

    private float _totalVideoLength = 0f;
    private float _elapsedTime = 0f;

    protected override void Validate()
    {
        ValidateEssentialComponent(_label, nameof(_label));
    }

    public void SetTotalVideoLength(float time)
    {
        _totalVideoLength = time;

        UpdateText();
    }

    public void SetElapsedTIme(float time)
    {
        _elapsedTime = time;

        UpdateText();
    }

    private void UpdateText()
    {
        string totalVideoLengthText = GetFormattedTimeText(_totalVideoLength);
        string elapsedTimeText = GetFormattedTimeText(_elapsedTime);

        _label.SetText($"{elapsedTimeText} / {totalVideoLengthText}");

        //Canvas.ForceUpdateCanvases();
        //_label.ForceMeshUpdate();
    }

    private string GetFormattedTimeText(float rawTime)
    {
        int totalSeconds = Mathf.FloorToInt(rawTime);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        return $"{minutes:00}:{seconds:00}";
    }
}
