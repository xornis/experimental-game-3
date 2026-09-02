using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class HealthVisuals : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Impact Settings")]
    [SerializeField] private Vector3 impactScale = new Vector3(1f, -1f, 1f);
    [SerializeField] private float impactDuration = 0.1f;
    [SerializeField] private float recoveryDuration = 0.1f;
    [SerializeField] private float maxRotation = 45f;
    [SerializeField] private Ease impactEase = Ease.InElastic;

    private Color originalColor;
    private Tween impactTween;

    private Health health;

    private Transform VisualTransform => spriteRenderer.transform;

    private void Awake()
    {
        originalColor = spriteRenderer.color;

        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.Damaged += HandleDamage;
    }

    private void OnDisable()
    {
        health.Damaged -= HandleDamage;
    }

    private void OnDestroy()
    {
        impactTween?.Kill();
    }

    private void HandleDamage(int damage)
    {
        PlayDamageFeedback(damage);
    }

    private void PlayDamageFeedback(int damage)
    {
        PlayImpact();
    }

    private void PlayImpact()
    {
        impactTween?.Kill();

        VisualTransform.localScale = Vector3.one;
        VisualTransform.localRotation = Quaternion.identity;
        spriteRenderer.color = originalColor;

        Color invertedColor = new Color(
            1f - originalColor.r,
            1f - originalColor.g,
            1f - originalColor.b);

        float rotation = Random.Range(-maxRotation, maxRotation);

        impactTween = DOTween.Sequence()
            .Append(spriteRenderer.DOColor(
                invertedColor,
                0f))
            .Append(
                VisualTransform.DOScale(
                    impactScale,
                    impactDuration)
                .SetEase(impactEase))
            .Join(
                VisualTransform.DORotate(
                    new Vector3(rotation, rotation, rotation),
                    impactDuration)
                .SetEase(impactEase))
            .Join(
                spriteRenderer.DOColor(
                    originalColor,
                    impactDuration))
            .Append(
                VisualTransform.DOScale(
                    Vector3.one,
                    recoveryDuration)
                .SetEase(impactEase))
            .Join(
                VisualTransform.DORotate(
                    Vector3.zero,
                    recoveryDuration)
                .SetEase(impactEase));
    }
}
