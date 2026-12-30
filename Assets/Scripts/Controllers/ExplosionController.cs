using System.Collections;
using UnityEngine;

public class ExplosionController : MonoBehaviour
{
    public float impactEffectDuration = 1f; // Duration for which the impact effect should last
    public float impactEffectStartScale = 0f; // Scale of the impact effect
    public float impactEffectEndScale = 2f; // Scale of the impact effect

    void Start()
    {
        StartCoroutine(Explode());
    }

    public void Initialize(float effectStartScale, float effectEndScale, float effectDuration)
    {
        impactEffectStartScale = effectStartScale;
        impactEffectEndScale = effectEndScale;
        impactEffectDuration = effectDuration;
    }

    private IEnumerator Explode()
    {
        Vector3 startScale = Vector3.one * impactEffectStartScale;
        Vector3 endScale = Vector3.one * impactEffectEndScale;
        transform.localScale = startScale;

        float elapsedTime = 0f;
        while (elapsedTime < impactEffectDuration)
        {
            float progress = elapsedTime / impactEffectDuration;
            transform.localScale = Vector3.Lerp(startScale, endScale, progress);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.localScale = endScale;
        Destroy(gameObject);
    }
}
