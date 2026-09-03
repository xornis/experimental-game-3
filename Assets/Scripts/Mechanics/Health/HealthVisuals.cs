using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class HealthVisuals : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Impact Settings")]
    [SerializeField, Range(0f, 2f)] private float maxScaleChange = 0.5f;
    [SerializeField] private float maxRotation = 25f;
    [SerializeField] private float impactDuration = 0.15f;
    [SerializeField] private Ease impactEase = Ease.InElastic;
    [SerializeField] private bool useScaleChange = true;
    [SerializeField] private bool useRotateChange = true;
    [SerializeField] private bool useColorChange = true;

    private Color originalColor;
    private Tween scaleTween;
    private Tween rotateTween;
    private Tween colorTween;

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
        scaleTween?.Kill();
        rotateTween?.Kill();
        colorTween?.Kill();
    }

    private void HandleDamage(int damage)
    {
        PlayDamageFeedback(damage);
    }

    private void PlayDamageFeedback(int damage)
    {
        PlayImpact(damage);
    }

    private void PlayImpact(int damage)
    {
        ResetVisuals();

        if (useScaleChange) PlayScale(damage);
        if (useRotateChange) PlayRotate(damage);
        if (useColorChange) PlayColor();
    }

    private void PlayScale(int damage)
    {
        float squash = CalculateImpactChange(damage, maxScaleChange);

        InvertImpact(squash);

        Vector3 scale = new Vector3(1f + squash, 1f - squash, 1f);

        scaleTween = VisualTransform
            .DOScale(scale, impactDuration)
            .SetEase(impactEase)
            .SetLoops(2, LoopType.Yoyo);
    }

    private void PlayRotate(int damage)
    {
        float rotation = CalculateImpactChange(damage, maxRotation);

        InvertImpact(rotation);

        rotateTween = VisualTransform
            .DORotate(
                new Vector3(0f, 0f, rotation),
                impactDuration)
            .SetEase(impactEase)
            .SetLoops(2, LoopType.Yoyo);
    }

    private void PlayColor()
    {
        Color invertedColor = new Color(
            1f - originalColor.r,
            1f - originalColor.g,
            1f - originalColor.b);

        spriteRenderer.color = invertedColor;

        colorTween = spriteRenderer.DOColor(originalColor, impactDuration);
    }

    private float CalculateImpactChange(int damage, float maxImpact)
    {
        float damageRatio = (float)damage / health.MaxHealth;
        return Mathf.Sqrt(damageRatio) * maxImpact;
    }

    private void InvertImpact(float impact)
    {
        if (Random.value < 0.5f) impact *= -1f;
    }

    private void ResetVisuals()
    {
        scaleTween?.Kill();
        rotateTween?.Kill();
        colorTween?.Kill();

        VisualTransform.localScale = Vector3.one;
        VisualTransform.localRotation = Quaternion.identity;
        spriteRenderer.color = originalColor;
    }
}
