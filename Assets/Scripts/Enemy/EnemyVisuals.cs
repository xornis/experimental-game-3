using System.Collections;
using UnityEngine;

public class EnemyVisuals : MonoBehaviour
{
    [SerializeField] private Transform timingRingTransform;
    [SerializeField] private Vector3 startRingScale = new Vector3(3f, 3f, 1f);
    [SerializeField] private Vector3 targetRingScale = new Vector3(1f, 1f, 1f);

    private Coroutine currentAnimateCoroutine;

    private void Start()
    {
        ResetVisuals();
    }

    public void PlayWindUpAnimation(float duration)
    {
        if (currentAnimateCoroutine != null) StopCoroutine(currentAnimateCoroutine);
        currentAnimateCoroutine = StartCoroutine(AnimateRing(duration));
    }

    public void ResetVisuals()
    {
        if (currentAnimateCoroutine != null) StopCoroutine(currentAnimateCoroutine);
        if (timingRingTransform != null) timingRingTransform.localScale = Vector3.zero;
    }

    private IEnumerator AnimateRing(float duration)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            if (timingRingTransform != null)
            {
                timingRingTransform.localScale = Vector3.Lerp(startRingScale, targetRingScale, t);
            }
            yield return null;
        }

        if (timingRingTransform != null) timingRingTransform.localScale = targetRingScale;
    }
}
