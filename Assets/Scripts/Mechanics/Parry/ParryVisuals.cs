using DG.Tweening;
using UnityEngine;

public class ParryVisuals : MonoBehaviour
{
    [SerializeField] private SpriteRenderer feedbackSprite;

    [Header("Visual Settings")]
    [SerializeField] private Vector3 parryPunchScale;
    [SerializeField] private Vector3 safeParryPunchScale;
    [SerializeField] private float duration = 0.25f;

    private Tween feedbackTween;

    private void Start()
    {
        if (feedbackSprite != null)
        {
            Color c = feedbackSprite.color;
            c.a = 0f;
            feedbackSprite.color = c;
        }
    }
    
    private void OnDestroy()
    {
        feedbackTween?.Kill();
    }

    public void PlayParryFeedback(ParryQuality result)
    {
        PlayFeedback(GetParryColor(result), parryPunchScale);
    }

    public void PlaySafeParryFeedback(SafeParryResult result)
    {
        PlayFeedback(GetSafeParryColor(result), safeParryPunchScale);
    }

    public void PlayNoParryFeedback()
    {
        PlayFeedback(Color.grey, parryPunchScale);
    }

    private void PlayFeedback(Color color, Vector3 punchScale)
    {
        if (feedbackSprite == null) return;

        feedbackTween?.Kill();

        feedbackSprite.transform.localScale = Vector3.one;

        color.a = 1f;
        feedbackSprite.color = color;

        Sequence seq = DOTween.Sequence();

        seq.Join(feedbackSprite.transform
            .DOScale(punchScale, duration)
            .SetEase(Ease.OutQuad));

        seq.Join(feedbackSprite
            .DOFade(0f, duration)
            .SetEase(KeepVisibleThenFade()));

        feedbackTween = seq;
    }

    private Ease KeepVisibleThenFade()
    {
        return Ease.InCubic;
    }

    private Color GetParryColor(ParryQuality result)
    {
        return result switch
        {
            ParryQuality.Perfect => Color.cyan,
            ParryQuality.Great => Color.green,
            ParryQuality.Okay => Color.yellow,
            ParryQuality.Bad => Color.orange,
            ParryQuality.Miss => Color.red,
            _ => Color.gray
        };
    }

    private Color GetSafeParryColor(SafeParryResult result) => result switch
    {
        SafeParryResult.Success => Color.darkGreen,
        SafeParryResult.Failure => Color.darkRed,
        _ => Color.gray
    };
}
