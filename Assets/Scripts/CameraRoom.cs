using UnityEngine;
using UnityEngine.Events;

/// <summary>Camera-room investigation beats and black-box handoff.</summary>
public class CameraRoom : MonoBehaviour
{
    [SerializeField] private UnityEvent onDarrenLost;
    private int beat;
    private bool complete;

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(24, 24, 520, 230), "CAMERA ROOM · DARREN WATKINS JR. (FE)", GUI.skin.window);
        if (complete) GUILayout.Label("Black-box handoff. Darren is lost; control passes to Case.");
        else if (beat == 0)
        {
            GUILayout.Label("Monitor reflection shifts; a dark figure crosses the feed.");
            if (GUILayout.Button("Inspect the monitor bank")) beat++;
        }
        else if (beat == 1)
        {
            GUILayout.Label("Flashlight catches an empty corridor.");
            if (GUILayout.Button("Check the corridor")) beat++;
        }
        else
        {
            GUILayout.Label("The injury is not shown: hard cut to black with a wet gasp.");
            if (GUILayout.Button("Black-box handoff")) { complete = true; onDarrenLost?.Invoke(); }
        }
        GUILayout.EndArea();
    }
}
