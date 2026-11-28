using System.Collections;
using UnityEngine;

/// <summary>Non-gory death presentation: hard black cut, wet gasp and only a sparse abstract mark.</summary>
public sealed class BlackBoxDeathFX : MonoBehaviour
{
    [SerializeField] private CanvasGroup blackOverlay;
    [SerializeField] private AudioSource wetGasp;
    [SerializeField] private GameObject sparseMark;
    [SerializeField] private ParticleSystem keiSparks;
    private Coroutine deathRoutine;

    public void PlayDeath()
    {
        if (deathRoutine == null) deathRoutine = StartCoroutine(BlackBoxDeath());
    }

    private IEnumerator BlackBoxDeath()
    {
        if (blackOverlay != null)
        {
            blackOverlay.gameObject.SetActive(true);
            blackOverlay.alpha = 1f;
        }
        if (wetGasp != null) wetGasp.Play();
        yield return new WaitForSeconds(0.35f);
        if (sparseMark != null) sparseMark.SetActive(true);
        deathRoutine = null;
    }

    /// <summary>Case's shot reads as a white flash and unstable energy sparks, never blood.</summary>
    public void FlashKeiHit()
    {
        if (keiSparks != null) keiSparks.Play();
    }
}
