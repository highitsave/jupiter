using UnityEngine;

/// <summary>Case hears Joe's confession, fires off-screen, then reaches the pod.</summary>
public sealed class Confrontation : MonoBehaviour
{
    [SerializeField] private AudioSource voice;
    [SerializeField] private AudioClip confession, finalWhisper, shot, wetGasp;
    [SerializeField] private BlackBoxDeathFX deathFx;
    [SerializeField] private Light muzzleFlash;
    private bool confessed, joeDead, finalWord, leaving;

    private void Start()
    {
        BuildConnector();
        if (!muzzleFlash) { var flash = new GameObject("Single white muzzle flash").AddComponent<Light>(); flash.type = LightType.Point; flash.color = Color.white; flash.intensity = 0; flash.range = 7; flash.transform.position = new Vector3(0, 1.6f, 2.5f); muzzleFlash = flash; }
        Debug.Log("CONFRONTATION — E: listen at comms / respond. Space: fire after Joe appears. Enter: move to the pod.");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!confessed) HearConfession();
            else if (joeDead && !finalWord) DeliverFinalWord();
        }
        if (confessed && !joeDead && Input.GetKeyDown(KeyCode.Space)) ShootJoe();
        if (finalWord && !leaving && Input.GetKeyDown(KeyCode.Return))
        {
            leaving = true;
            GameManager.Instance?.LoadScene("EscapePod");
        }
    }

    private void BuildConnector()
    {
        Make("Pod connector floor", new Vector3(0, -.15f, 0), new Vector3(5, .3f, 12));
        Make("Comms panel", new Vector3(-1.8f, 1.4f, -2), new Vector3(.5f, .9f, .2f));
        Make("Escape pod hatch", new Vector3(0, 1.3f, 5), new Vector3(2.3f, 2.6f, .18f));
        Make("Dark service alcove", new Vector3(1.8f, 1.3f, -4), new Vector3(1.4f, 2.5f, .3f));
        var joe = GameObject.CreatePrimitive(PrimitiveType.Capsule); joe.name = "Joe at distant doorway"; joe.transform.position = new Vector3(0, 1, 2.5f); joe.transform.localScale = new Vector3(.55f, 1.15f, .45f);
    }

    private static void Make(string label, Vector3 position, Vector3 scale) { var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = label; go.transform.position = position; go.transform.localScale = scale; }

    private void HearConfession()
    {
        confessed = true;
        if (voice && confession) voice.PlayOneShot(confession);
        Debug.Log("JOE (comms): I did it. The murders — all of them. CASE: You're evil. Joe appears in the far doorway.");
    }

    private void ShootJoe()
    {
        joeDead = true;
        if (voice && shot) voice.PlayOneShot(shot);
        if (muzzleFlash) StartCoroutine(FlashOnce());
        var joe = GameObject.Find("Joe at distant doorway"); if (joe) Destroy(joe);
        System.Action afterBlack = () => Debug.Log("A beat of silence. From behind Case: CASE. The alcove is empty. Press Enter for the pod.");
        if (deathFx) deathFx.PlayDeath(wetGasp, afterBlack); else afterBlack();
    }

    private System.Collections.IEnumerator FlashOnce()
    {
        muzzleFlash.intensity = 8;
        yield return new WaitForSeconds(.045f);
        muzzleFlash.intensity = 0;
    }

    private void DeliverFinalWord()
    {
        finalWord = true;
        if (voice && finalWhisper) voice.PlayOneShot(finalWhisper);
        Debug.Log("[A single dry whisper from behind] Case. The service alcove is empty. Enter to proceed.");
    }
}
