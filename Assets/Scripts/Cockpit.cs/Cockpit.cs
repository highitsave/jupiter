using UnityEngine;

/// <summary>Forrest's orbit stabilization, diagnostics, Gubby sighting and fatal handoff to Case.</summary>
public sealed class Cockpit : MonoBehaviour
{
    [SerializeField] private AudioSource cockpitAudio;
    [SerializeField] private AudioClip engineLoop, radioStatic, wetGasp;
    [SerializeField] private BlackBoxDeathFX deathFx;
    [SerializeField] private Transform player;
    private bool diagnostics, trimSet, powerRouted, sighting, handoff;
    private float orbitDrift = 8f;

    private void Start()
    {
        BuildCockpit();
        if (!player && Camera.main) player = Camera.main.transform;
        if (cockpitAudio && engineLoop) { cockpitAudio.clip = engineLoop; cockpitAudio.loop = true; cockpitAudio.Play(); }
        Debug.Log("COCKPIT — Forrest: E diagnostics, 1 attitude trim, 2 route reserve power, 3 inspect canopy.");
    }

    private void Update()
    {
        if (player) player.position += (player.right * Input.GetAxisRaw("Horizontal") + player.forward * Input.GetAxisRaw("Vertical")) * 1.5f * Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.E) && !diagnostics) { diagnostics = true; Debug.Log("ENGINE DIAGNOSTICS: orbital correction unstable — trim attitude and route reserve power."); }
        if (Input.GetKeyDown(KeyCode.Alpha1)) { trimSet = true; orbitDrift = 2f; Debug.Log("ATTITUDE TRIM engaged. Orbit drift falling."); }
        if (Input.GetKeyDown(KeyCode.Alpha2)) { powerRouted = true; Debug.Log("RESERVE POWER routed to the orbit engine."); }
        if (diagnostics && trimSet && powerRouted) orbitDrift = Mathf.MoveTowards(orbitDrift, 0, Time.deltaTime * .25f);
        if (Input.GetKeyDown(KeyCode.Alpha3) && !sighting) SeeGubby();
        if (sighting && !handoff && (Input.GetKeyDown(KeyCode.Return) || orbitDrift <= .05f)) FatalHandoff();
    }

    private void BuildCockpit()
    {
        Make("Cockpit deck", new Vector3(0, -.15f, 0), new Vector3(8, .3f, 10));
        Make("Forward viewport — Jupiter", new Vector3(0, 2.2f, 4.8f), new Vector3(6, 3.8f, .15f));
        Make("Engine diagnostics console", new Vector3(-2, 1, 1), new Vector3(1.3f, 1.1f, .55f));
        Make("Attitude trim yoke", new Vector3(0, 1.2f, 1.3f), new Vector3(.2f, .8f, .2f));
        Make("Reserve power panel", new Vector3(2, 1, 1), new Vector3(1.2f, .7f, .25f));
        var warning = new GameObject("Orbit warning light").AddComponent<Light>(); warning.type = LightType.Point; warning.color = new Color(1f, .24f, .08f); warning.range = 5; warning.intensity = 1.2f; warning.transform.position = new Vector3(0, 2.8f, 0);
    }
    private static void Make(string label, Vector3 position, Vector3 scale) { var o = GameObject.CreatePrimitive(PrimitiveType.Cube); o.name = label; o.transform.position = position; o.transform.localScale = scale; }

    private void SeeGubby()
    {
        sighting = true;
        Make("Gubby silhouette beyond canopy", new Vector3(.8f, 2.5f, 7f), new Vector3(.45f, 1.5f, .35f));
        if (cockpitAudio && radioStatic) cockpitAudio.PlayOneShot(radioStatic);
        Debug.Log("FORREST: Is that a Gubby? A dark shape floats beyond Jupiter, then the cockpit lights fail. Press Enter.");
    }

    private void FatalHandoff()
    {
        handoff = true;
        System.Action next = () => GameManager.Instance?.BeginHandoff("CaseStand", "Forrest Waldron (PLT)");
        if (deathFx) deathFx.PlayDeath(wetGasp, next); else next();
    }
}
