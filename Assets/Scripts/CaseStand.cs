using UnityEngine;

/// <summary>Range beat with physical reload steps and non-gory Kei hit effects.</summary>
public class CaseStand : MonoBehaviour
{
    private bool hasSpare;
    private bool seated;
    private bool chambered;
    private bool rangeClear;
    private float flashUntil;
    private void OnGUI()
    {
        if (Time.time < flashUntil) GUI.backgroundColor = Color.white;
        GUILayout.BeginArea(new Rect(24,24,560,330), "CASE STAND · RANGE", GUI.skin.window);
        GUILayout.Label("Pick up a spare magazine; bring it to the well and release to seat.");
        if (!hasSpare && GUILayout.Button("R · Pick up spare magazine")) hasSpare = true;
        if (hasSpare && !seated && GUILayout.Button("Release magazine into well")) { seated = true; hasSpare = false; }
        if (seated && !chambered && GUILayout.Button("E · Pull slide and release")) chambered = true;
        if (chambered && !rangeClear && GUILayout.Button("SPACE · Fire at Kei")) { flashUntil = Time.time + .18f; chambered = false; rangeClear = true; }
        if (rangeClear) GUILayout.Label("White flash; Kei breaks into unstable energy sparks. No blood or visible injury.");
        if (!rangeClear) GUILayout.Label("Magazine: " + (seated ? "seated" : hasSpare ? "in hand" : "holstered") + " · Chamber: " + (chambered ? "ready" : "empty"));
        GUILayout.EndArea();
        GUI.backgroundColor = Color.white;
    }
}
