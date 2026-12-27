using DG.Tweening;
using Snek.Utilities;
using UnityEngine;
using UnityEngine.UI;

[UseSnekInspector]
public class PortfolioCategoryPagedCarousel : SnekPagedCarousel, ISnekInitializableManual
{
    [SerializeField] private RectMask2D _rectMask;
    [SerializeField] private float _sideMaskSoftnessMax = 70f;
    [SerializeField] private AnimationCurve _sideMaskSoftnessCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    protected override void Validate()
    {
        ValidateEssentialComponent(_rectMask, nameof(_rectMask));

        base.Validate();
    }

    protected override void OnNextPageButtonClick()
    {
        if (!IsAnimationRunning())
            DOTween.Sequence(AnimateSideMaskSmoothing());

        base.OnNextPageButtonClick();
    }

    protected override void OnPreviousPageButtonClick()
    {
        if (!IsAnimationRunning())
            DOTween.Sequence(AnimateSideMaskSmoothing());
            
        base.OnPreviousPageButtonClick();
    }

    private Tween AnimateSideMaskSmoothing()
    {
        return DOTween.To(animateValue, 0f, 1f, _slideDuration);

        void animateValue(float t)
        {
            float tCurved = _sideMaskSoftnessCurve.Evaluate(t);

            float currentSmoothnessRaw = Mathf.LerpUnclamped(0f, _sideMaskSoftnessMax, tCurved);
            int currentSmoothness = Mathf.RoundToInt(currentSmoothnessRaw);

            _rectMask.softness = new Vector2Int(currentSmoothness, 0);
        }
    }
}
