using DG.Tweening;
using UnityEngine;

public class EnemyVisuals : MonoBehaviour
{
    [SerializeField] private Transform timingRingTransform;
    [SerializeField] private Vector3 startRingScale = new Vector3(3f, 3f, 1f);
    [SerializeField] private Vector3 targetRingScale = new Vector3(1f, 1f, 1f);

    private Tween scaleTween;

    private void Start()
    {
        ResetVisuals();
    }

    private void OnDestroy()
    {
        scaleTween?.Kill();
    }

    public void PlayWindUpAnimation(float duration)
    {
        scaleTween?.Kill();

        if (timingRingTransform == null) return;

        timingRingTransform.localScale = startRingScale;

        scaleTween = timingRingTransform.DOScale(targetRingScale, duration).SetEase(Ease.Linear);
    }

    public void ResetVisuals()
    {
        scaleTween?.Kill();
        if (timingRingTransform != null)
            timingRingTransform.localScale = Vector3.zero;
    }
}
