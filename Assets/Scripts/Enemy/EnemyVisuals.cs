using DG.Tweening;
using UnityEngine;

public class EnemyVisuals : MonoBehaviour
{
    [SerializeField] private Transform timingRingTransform;
    [SerializeField] private Transform attackRingTransform;
    [SerializeField] private Vector3 startRingScale = new Vector3(1f, 1f, 1f);

    private Tween scaleTween;

    private void Start()
    {
        ResetVisuals();
    }

    private void OnDestroy()
    {
        scaleTween?.Kill();
    }

    public void PlayWindUpAnimation(AttackPattern attack)
    {
        scaleTween?.Kill();

        Vector3 ringScale = new Vector3(attack.hitRadius * 2f, attack.hitRadius * 2f, 1f);

        timingRingTransform.localScale = startRingScale;
        attackRingTransform.localScale = ringScale;

        scaleTween = timingRingTransform.DOScale(ringScale, attack.windUpDuration).SetEase(Ease.Linear);
    }

    public void ResetVisuals()
    {
        scaleTween?.Kill();

        if (timingRingTransform != null)
            timingRingTransform.localScale = Vector3.zero;

        if (attackRingTransform != null)
            attackRingTransform.localScale = Vector3.zero;
    }
}
