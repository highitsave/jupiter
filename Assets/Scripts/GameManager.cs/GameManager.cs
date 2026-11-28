using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Persistent seven-scene chain; each off-screen death hands control to the next survivor.</summary>
public sealed class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static readonly string[] SceneOrder = { "CameraRoom", "Armory", "LowerDeck", "Cockpit", "CaseStand", "Confrontation", "EscapePod" };
    private readonly HashSet<string> losses = new HashSet<string>();
    public string CurrentCrew { get; private set; } = "Darren Watkins Jr. (FE)";
    public IReadOnlyCollection<string> Casualties => losses;
    private bool handoffRunning;

    private void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this; DontDestroyOnLoad(gameObject);
    }

    public void BeginHandoff(string nextScene, string deceased)
    {
        if (handoffRunning) return;
        if (!string.IsNullOrWhiteSpace(deceased)) losses.Add(deceased);
        handoffRunning = true;
        StartCoroutine(LoadAfterBlack(nextScene));
    }

    public void LoadScene(string sceneName)
    {
        if (System.Array.IndexOf(SceneOrder, sceneName) < 0) { Debug.LogError("Unknown scene: " + sceneName); return; }
        CurrentCrew = CrewFor(sceneName);
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator LoadAfterBlack(string sceneName)
    {
        yield return new WaitForSecondsRealtime(.65f);
        CurrentCrew = CrewFor(sceneName);
        if (Application.CanStreamedLevelBeLoaded(sceneName)) SceneManager.LoadScene(sceneName);
        else Debug.LogError("Scene '" + sceneName + "' is not in Build Settings. Run Jupiter > Build Scene Scaffold.");
        handoffRunning = false;
    }

    private static string CrewFor(string scene) => scene switch
    {
        "CameraRoom" => "Darren Watkins Jr. (FE)", "Armory" => "Mateo O. Algo (MS)",
        "LowerDeck" => "Joseph J. Bartolozzi (SO)", "Cockpit" => "Forrest Waldron (PLT)",
        "CaseStand" or "Confrontation" or "EscapePod" => "Case D. Baker (CDR)", _ => "Unknown"
    };

    public string EndingCard() => losses.Count + " casualties. " + (5 - losses.Count) + " survivor" + (losses.Count == 4 ? "." : "s.");
}
