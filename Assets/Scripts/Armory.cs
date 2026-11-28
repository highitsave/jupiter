using UnityEngine;
using UnityEngine.Events;

/// <summary>Armory beat flow: empty lockers, Kei rush, and Mateo's black-box handoff.</summary>
public class Armory : MonoBehaviour
{
    [SerializeField] private UnityEvent onMateoLost;
    private int beat;
    private bool complete;

    public void SearchFirstLocker()
    {
        if (beat != 0) return;
        beat = 1;
    }

    public void SearchSecondLocker()
    {
        if (beat != 1) return;
        beat = 2;
    }

    public void RunToCrewDoor()
    {
        if (beat != 2) return;
        beat = 3;
    }

    public void TriggerBlackBoxHandoff()
    {
        if (complete || beat != 3) return;
        complete = true;
        onMateoLost?.Invoke();
    }

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(24, 24, 520, 260), "ARMORY · MATEO O. ALGO", GUI.skin.window);
        if (complete)
        {
            GUILayout.Label("Black-box handoff. Mateo is lost; control passes to Joe.");
        }
        else if (beat == 0)
        {
            GUILayout.Label("A jammed locker holds a flashlight, no firearm.");
            if (GUILayout.Button("Search first locker")) SearchFirstLocker();
        }
        else if (beat == 1)
        {
            GUILayout.Label("The second locker is empty. Case has the only live gun.");
            if (GUILayout.Button("Search second locker")) SearchSecondLocker();
        }
        else if (beat == 2)
        {
            GUILayout.Label("Keis rush from the dark. Run to the crew door.");
            if (GUILayout.Button("Run to crew door")) RunToCrewDoor();
        }
        else
        {
            GUILayout.Label("Hard cut to black with a wet gasp; the injury is not shown.");
            if (GUILayout.Button("Black-box handoff")) TriggerBlackBoxHandoff();
        }
        GUILayout.EndArea();
    }
}
