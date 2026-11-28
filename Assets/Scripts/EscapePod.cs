using System.Collections;
using UnityEngine;

/// <summary>Escape-pod survivor epilogue plus a distinct, optional moon-landing bad-ending route.</summary>
public class EscapePod : MonoBehaviour
{
    private enum EndingState { Choice, Survivor, MoonLanding, BlackBox, BadEnding }
    [Header("Optional black-box audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip wetGasp;
    [SerializeField, Min(0f)] private float gaspDuration = 1.4f;
    private EndingState state = EndingState.Choice;
    private Texture2D pixel;
    private Texture2D splat;

    private void Awake()
    {
        pixel = new Texture2D(1, 1);
        pixel.SetPixel(0, 0, Color.black);
        pixel.Apply();
        splat = MakeSparseSplat();
    }

    /// <summary>The canon transcript ending is preserved verbatim.</summary>
    public void ShowCanonSurvivorEpilogue() => state = EndingState.Survivor;

    /// <summary>Reachable alternate branch: after landing, Case is alone at the moon site.</summary>
    public void BeginMoonLandingBadEnding()
    {
        if (state != EndingState.BadEnding && state != EndingState.BlackBox)
            StartCoroutine(MoonLandingEnding());
    }

    private IEnumerator MoonLandingEnding()
    {
        state = EndingState.MoonLanding;
        yield return new WaitForSeconds(0.45f);
        state = EndingState.BlackBox; // No visible wound or body; cut to black on the hit.
        if (audioSource != null && wetGasp != null)
            audioSource.PlayOneShot(wetGasp);
        yield return new WaitForSeconds(gaspDuration);
        state = EndingState.BadEnding;
    }

    private void OnGUI()
    {
        if (state == EndingState.BlackBox || state == EndingState.BadEnding)
        {
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), pixel);
            if (state == EndingState.BlackBox)
            {
                // One small dark mark and only a few trailing drips; no spray or visible wound.
                GUI.DrawTexture(new Rect(Screen.width * 0.49f, Screen.height * 0.67f, 24, 14), splat);
                GUI.color = new Color(0.16f, 0.025f, 0.025f, 1f);
                GUI.DrawTexture(new Rect(Screen.width * 0.495f, Screen.height * 0.69f, 2, 12), pixel);
                GUI.DrawTexture(new Rect(Screen.width * 0.51f, Screen.height * 0.69f, 2, 8), pixel);
                GUI.DrawTexture(new Rect(Screen.width * 0.52f, Screen.height * 0.68f, 2, 10), pixel);
                GUI.color = Color.white;
                return;
            }
            DrawCard("BAD ENDING", "CASE D. BAKER — BLEEDS OUT AT THE JUPITER MOON LANDING SITE");
            return;
        }

        GUILayout.BeginArea(new Rect(24, 24, Screen.width - 48, Screen.height - 48));
        GUILayout.Label("ESCAPE POD · CASE D. BAKER");
        if (state == EndingState.Survivor)
        {
            GUILayout.Label("4 CASUALTIES. 1 SURVIVOR.");
            GUILayout.Label("Canon transcript epilogue — Case survives.");
            if (GUILayout.Button("Alternate route: land on Jupiter's moon"))
                BeginMoonLandingBadEnding();
        }
        else if (state == EndingState.Choice)
        {
            GUILayout.Label("Choose an ending route.");
            if (GUILayout.Button("Canon survivor epilogue — 4 casualties. 1 survivor."))
                ShowCanonSurvivorEpilogue();
            if (GUILayout.Button("Alternate route: after landing, Case remains at the moon site"))
                BeginMoonLandingBadEnding();
        }
        else if (state == EndingState.MoonLanding)
        {
            GUILayout.Label("Jupiter's moon · landing site. Case is alone.");
            GUILayout.Label("A hit. The injury is never shown.");
        }
        GUILayout.EndArea();
    }

    private static void DrawCard(string title, string subtitle)
    {
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 36, fontStyle = FontStyle.Bold };
        GUIStyle subStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 16, wordWrap = true };
        GUI.Label(new Rect(20, Screen.height * 0.39f, Screen.width - 40, 60), title, titleStyle);
        GUI.Label(new Rect(20, Screen.height * 0.51f, Screen.width - 40, 60), subtitle, subStyle);
    }

    private static Texture2D MakeSparseSplat()
    {
        const int width = 24, height = 14;
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        Color dark = new Color(0.16f, 0.025f, 0.025f, 1f);
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            float dx = (x - 12f) / 11f;
            float dy = (y - 7f) / 6f;
            texture.SetPixel(x, y, dx * dx + dy * dy < 1f ? dark : Color.clear);
        }
        texture.Apply();
        return texture;
    }
}
