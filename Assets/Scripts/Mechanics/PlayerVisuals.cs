using DG.Tweening;
using UnityEngine;

public class PlayerVisuals : MonoBehaviour
{
    [SerializeField] private SpriteRenderer feedbackSprite;

    [Header("Visual Settings")]
    [SerializeField] private Vector3 punchScale = new Vector3(1.8f, 1.8f, 1f);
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
        if (feedbackSprite == null) return;

        feedbackTween?.Kill();

        Color feedbackColor = result switch
        {
            ParryQuality.Perfect => Color.cyan,
            ParryQuality.Great => Color.green,
            ParryQuality.Okay => Color.yellow,
            ParryQuality.Bad => new Color(1f, 0.5f, 0f),
            _ => Color.red 
        };

        feedbackSprite.transform.localScale = Vector3.one;
        feedbackColor.a = 1f;
        feedbackSprite.color = feedbackColor;

        Sequence seq = DOTween.Sequence();

        seq.Join(feedbackSprite.transform.DOScale(punchScale, duration).SetEase(Ease.OutQuad));
        seq.Join(feedbackSprite.DOFade(0f, duration).SetEase(KeepVisibleThenFade()));

        feedbackTween = seq;
    }

    private Ease KeepVisibleThenFade()
    {
        return Ease.InCubic;
    }
}
