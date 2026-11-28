using UnityEngine;
using UnityEngine.Events;

/// <summary>Lower-deck radio search and black-box transfer of control.</summary>
public class LowerDeck : MonoBehaviour
{
    [SerializeField] private UnityEvent onJoeLost;
    private int beat;
    private bool complete;

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(24,24,520,240), "LOWER DECK · JOSEPH J. BARTOLOZZI (SO)", GUI.skin.window);
        if (complete) GUILayout.Label("Black-box handoff. Joe is lost; control returns to Case.");
        else if (beat == 0)
        {
            GUILayout.Label("JOE: ‘HELLO? HELLO?’ Radio hiss. No answer.");
            if (GUILayout.Button("Search the bulkhead")) beat++;
        }
        else if (beat == 1)
        {
            GUILayout.Label("Darren’s access tag lies on the deck.");
            if (GUILayout.Button("Take the tag and open the bulkhead")) beat++;
        }
        else
        {
            GUILayout.Label("A shadow moves in the reflection. The injury is not shown.");
            if (GUILayout.Button("Hard cut to black · wet gasp · handoff")) { complete = true; onJoeLost?.Invoke(); }
        }
        GUILayout.EndArea();
    }
}
