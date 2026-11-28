using UnityEngine;

/// <summary>Joe's search, strange reflection encounter, and off-screen permadeath handoff.</summary>
public sealed class LowerDeck : MonoBehaviour
{
    [SerializeField] private AudioSource comms;
    [SerializeField] private AudioClip radioHiss, metalKnock, wetGasp;
    [SerializeField] private BlackBoxDeathFX deathFx;
    [SerializeField] private Transform player;
    private bool firstCall, secondCall, tagTaken, doorOpened, encounter, ended;

    private void Start()
    {
        BuildDeck();
        Debug.Log("LOWER DECK: Joe — find Darren's last signal. E: call/search/open; F: pick up tag.");
    }

    private void Update()
    {
        if (player) player.position += (player.right * Input.GetAxisRaw("Horizontal") + player.forward * Input.GetAxisRaw("Vertical")) * 2.6f * Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!firstCall) { firstCall = true; Debug.Log("HELLO? HELLO? [RADIO HISS]"); if (comms && radioHiss) comms.PlayOneShot(radioHiss); }
            else if (!secondCall) { secondCall = true; Debug.Log("The reply light flickers once. No answer."); }
            else if (!doorOpened && tagTaken) { doorOpened = true; Debug.Log("Bulkhead open. Follow the locator chirp to the grate."); }
            else if (doorOpened && !encounter) StartEncounter();
            else if (encounter && !ended) DieOffscreen();
        }
        if (Input.GetKeyDown(KeyCode.F) && !tagTaken) { tagTaken = true; Debug.Log("Darren's access tag picked up."); }
    }

    private void BuildDeck()
    {
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube); floor.name = "Lower deck floor"; floor.transform.position = new Vector3(0, -.2f, 0); floor.transform.localScale = new Vector3(8, .4f, 14);
        Make("Comms panel", new Vector3(-2, 1.2f, -4), new Vector3(.5f, 1.1f, .2f));
        Make("Sealed supply hatch", new Vector3(2, .6f, -2), new Vector3(1.3f, .9f, .15f));
        Make("Dropped headset and access tag", new Vector3(1, .35f, 1), new Vector3(.5f, .08f, .2f));
        Make("Grated crossing", new Vector3(0, -.02f, 4), new Vector3(2.6f, .08f, .5f));
        Make("Manual bulkhead", new Vector3(0, 1.2f, 6), new Vector3(2, 2.4f, .18f));
    }

    private static void Make(string n, Vector3 p, Vector3 s) { var o = GameObject.CreatePrimitive(PrimitiveType.Cube); o.name = n; o.transform.position = p; o.transform.localScale = s; }
    private void StartEncounter() { encounter = true; if (comms && metalKnock) comms.PlayOneShot(metalKnock); Debug.Log("A shadow crosses the reflection, closer this time. [METAL KNOCK]"); }
    private void DieOffscreen()
    {
        ended = true;
        System.Action handoff = () => GameManager.Instance?.BeginHandoff("Cockpit", "Joseph J. Bartolozzi (SO)");
        if (deathFx) deathFx.PlayDeath(wetGasp, handoff); else handoff();
    }
}
