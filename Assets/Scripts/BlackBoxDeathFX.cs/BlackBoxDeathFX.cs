using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Non-gory death presentation: hard black cut, wet gasp, abstract sparse marks only.</summary>
public sealed class BlackBoxDeathFX : MonoBehaviour
{
    [SerializeField] private bool optionalCartoonDeath = false;
    [SerializeField, Range(.1f, 1f)] private float blackHoldSeconds = .8f;
    private Canvas canvas;
    private Image blackPanel;
    private Coroutine active;

    private void Awake() => EnsureCanvas();

    public void PlayDeath(AudioClip wetGasp, Action onComplete = null)
    {
        if (active != null) StopCoroutine(active);
        active = StartCoroutine(DeathSequence(wetGasp, onComplete));
    }

    private IEnumerator DeathSequence(AudioClip gasp, Action done)
    {
        EnsureCanvas();
        blackPanel.color = Color.black;
        blackPanel.gameObject.SetActive(true); // hard cut: never render a wound
        if (gasp) AudioSource.PlayClipAtPoint(gasp, Camera.main ? Camera.main.transform.position : Vector3.zero);
        yield return new WaitForSecondsRealtime(blackHoldSeconds);
        if (optionalCartoonDeath) ShowCartoonSplat(); else ShowSparseAbstractMarks();
        yield return new WaitForSecondsRealtime(.25f);
        done?.Invoke();
        active = null;
    }

    private void EnsureCanvas()
    {
        if (canvas) return;
        var root = new GameObject("BlackBox FX Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 32000;
        var panel = new GameObject("Black box", typeof(RectTransform), typeof(Image)); panel.transform.SetParent(root.transform, false);
        blackPanel = panel.GetComponent<Image>(); blackPanel.color = Color.black;
        var rt = blackPanel.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        blackPanel.gameObject.SetActive(false);
    }

    private void ShowSparseAbstractMarks()
    {
        // One small dark splat and three trailing drops on black; no spray, wound, body or close-up.
        var splat = MakeMark("Small dark splat", new Vector2(.52f, .47f), new Vector2(24, 15), new Color(.12f, .015f, .02f, .82f));
        splat.transform.localRotation = Quaternion.Euler(0, 0, -12);
        for (int i = 0; i < 3; i++) MakeMark("Trailing drip", new Vector2(.52f + i * .014f, .445f - i * .035f), new Vector2(3, 7 + i), new Color(.12f, .015f, .02f, .75f));
    }

    private void ShowCartoonSplat()
    {
        MakeMark("Green neon goo", new Vector2(.5f, .46f), new Vector2(48, 28), new Color(.1f, 1f, .05f, .9f));
        var go = new GameObject("SPLAT", typeof(RectTransform), typeof(Text)); go.transform.SetParent(canvas.transform, false);
        var text = go.GetComponent<Text>(); text.text = "SPLAT"; text.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); text.fontSize = 30; text.color = Color.white; text.alignment = TextAnchor.MiddleCenter;
        var rect = text.rectTransform; rect.anchorMin = rect.anchorMax = new Vector2(.5f, .53f); rect.sizeDelta = new Vector2(160, 48);
    }

    private Image MakeMark(string label, Vector2 anchor, Vector2 size, Color color)
    {
        var go = new GameObject(label, typeof(RectTransform), typeof(Image)); go.transform.SetParent(canvas.transform, false);
        var image = go.GetComponent<Image>(); image.color = color; var rt = image.rectTransform;
        rt.anchorMin = rt.anchorMax = anchor; rt.sizeDelta = size; return image;
    }

    /// <summary>Case's Kei hit: brief white flash with unstable cyan energy particles, never blood.</summary>
    public void FlashKeiHit(Vector3 position)
    {
        StartCoroutine(WhiteHitFlash());
        var fx = new GameObject("Kei unstable energy sparks", typeof(ParticleSystem)); fx.transform.position = position;
        var ps = fx.GetComponent<ParticleSystem>(); var main = ps.main; main.startColor = new Color(.35f, .9f, 1f); main.startLifetime = .35f; main.startSpeed = 4f; main.startSize = .08f; main.maxParticles = 32;
        var emission = ps.emission; emission.rateOverTime = 0; emission.SetBursts(new[] { new ParticleSystem.Burst(0, 18) });
        var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Sphere; shape.radius = .12f; ps.Play(); Destroy(fx, 1f);
    }

    private IEnumerator WhiteHitFlash()
    {
        EnsureCanvas(); blackPanel.color = Color.white; blackPanel.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(.055f);
        blackPanel.gameObject.SetActive(false);
    }
}
