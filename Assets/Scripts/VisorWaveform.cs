using UnityEngine;
using UnityEngine.UI;

/// <summary>Drives a generated visor spectrum HUD from a live AudioSource FFT.</summary>
[RequireComponent(typeof(AudioSource))]
public sealed class VisorWaveform : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField, Range(16, 128)] private int bandCount = 64;
    [SerializeField, Min(0.01f)] private float sensitivity = 18f;
    [SerializeField, Range(0.01f, 1f)] private float smoothing = .22f;
    [SerializeField] private Color lowBandColor = new Color(.23f, .86f, .92f);
    [SerializeField] private Color highBandColor = new Color(1f, .3f, .28f);
    private float[] spectrum;
    private float[] levels;
    private Image[] bars;

    private void Awake()
    {
        if (!source) source = GetComponent<AudioSource>();
        bandCount = Mathf.Clamp(bandCount, 16, 128);
        spectrum = new float[1024]; levels = new float[bandCount];
        BuildHud();
    }

    private void Update()
    {
        if (!source || !source.isPlaying || spectrum == null) return;
        source.GetSpectrumData(spectrum, 0, FFTWindow.BlackmanHarris);
        for (int i = 0; i < bandCount; i++)
        {
            int start = Mathf.FloorToInt(Mathf.Pow(1024f, (float)i / bandCount));
            int end = Mathf.Max(start + 1, Mathf.FloorToInt(Mathf.Pow(1024f, (float)(i + 1) / bandCount)));
            float sum = 0f;
            for (int j = start; j < end && j < spectrum.Length; j++) sum += spectrum[j];
            float target = Mathf.Clamp01(sum * sensitivity * 10f);
            levels[i] = Mathf.Lerp(levels[i], target, target > levels[i] ? .75f : smoothing);
            var rect = bars[i].rectTransform;
            rect.anchorMin = new Vector2((float)i / bandCount, 0f);
            rect.anchorMax = new Vector2((float)(i + 1) / bandCount, levels[i]);
            rect.offsetMin = new Vector2(1f, 1f); rect.offsetMax = new Vector2(-1f, 0f);
            bars[i].color = Color.Lerp(lowBandColor, highBandColor, (float)i / bandCount);
        }
    }

    private void BuildHud()
    {
        var canvasObject = new GameObject("Visor spectrum HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 120;
        var panelObject = new GameObject("Spectrum panel", typeof(RectTransform), typeof(Image)); panelObject.transform.SetParent(canvas.transform, false);
        var panel = panelObject.GetComponent<Image>(); panel.color = new Color(.01f, .035f, .045f, .78f);
        var panelRect = panel.rectTransform; panelRect.anchorMin = new Vector2(.12f, .045f); panelRect.anchorMax = new Vector2(.88f, .19f); panelRect.offsetMin = Vector2.zero; panelRect.offsetMax = Vector2.zero;
        var labelObject = new GameObject("VISOR // LIVE AUDIO SPECTRUM", typeof(RectTransform), typeof(Text)); labelObject.transform.SetParent(panelObject.transform, false);
        var label = labelObject.GetComponent<Text>(); label.text = "VISOR // LIVE AUDIO SPECTRUM"; label.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); label.fontSize = 12; label.color = new Color(.55f, .94f, 1f); label.alignment = TextAnchor.UpperLeft;
        var labelRect = label.rectTransform; labelRect.anchorMin = new Vector2(.02f, .74f); labelRect.anchorMax = new Vector2(.98f, .98f); labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;
        var graphObject = new GameObject("FFT bands", typeof(RectTransform)); graphObject.transform.SetParent(panelObject.transform, false);
        var graph = graphObject.GetComponent<RectTransform>(); graph.anchorMin = new Vector2(.015f, .08f); graph.anchorMax = new Vector2(.985f, .72f); graph.offsetMin = graph.offsetMax = Vector2.zero;
        bars = new Image[bandCount];
        for (int i = 0; i < bandCount; i++)
        {
            var barObject = new GameObject("FFT band " + i, typeof(RectTransform), typeof(Image)); barObject.transform.SetParent(graph, false);
            bars[i] = barObject.GetComponent<Image>(); bars[i].raycastTarget = false; bars[i].color = lowBandColor;
            var r = bars[i].rectTransform; r.anchorMin = new Vector2((float)i / bandCount, 0f); r.anchorMax = new Vector2((float)(i + 1) / bandCount, 0f); r.offsetMin = new Vector2(1f, 1f); r.offsetMax = new Vector2(-1f, 1f);
        }
    }
}
