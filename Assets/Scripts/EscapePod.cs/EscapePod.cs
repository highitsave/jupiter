using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>Solo canonical ending: seal, pressurize, start, fail to launch, lose comms, survivor card.</summary>
public sealed class EscapePod : MonoBehaviour
{
    [SerializeField] private AudioSource engineAudio;
    [SerializeField] private AudioSource commsAudio;
    [SerializeField] private AudioClip engineStart, engineStall, commsStatic, finalLine;
    [SerializeField] private TMP_Text statusText;
    private bool hatchSealed, reserveRouted, engineAttempted, engineFailed, commsCut, endingShown;
    private float pressure;

    private void Start()
    {
        BuildPod();
        CreateHUD();
        SetStatus("CASE ALONE — E: seal hatch, then E: open comms. 1: route reserve power. 2: ignite. Enter: end.");
        Debug.Log("ESCAPE POD — Case is the sole crew member aboard. The other four are casualties.");
    }

    private void Update()
    {
        if (!endingShown)
        {
            if (Input.GetKeyDown(KeyCode.E) && !hatchSealed) SealHatch();
            else if (Input.GetKeyDown(KeyCode.E) && engineFailed && !commsCut) CutComms();
            if (hatchSealed && Input.GetKeyDown(KeyCode.Alpha1)) RoutePower();
            if (hatchSealed && reserveRouted && Input.GetKeyDown(KeyCode.Alpha2) && !engineAttempted) StartCoroutine(AttemptLaunch());
            if (engineFailed && commsCut && Input.GetKeyDown(KeyCode.Return)) ShowEnding();
        }
        if (!hatchSealed) pressure = Mathf.MoveTowards(pressure, 0, Time.deltaTime * .3f);
    }

    private void BuildPod()
    {
        Make("Pod cabin floor", new Vector3(0, -.15f, 0), new Vector3(4, .3f, 7));
        Make("Pilot seat", new Vector3(0, .75f, -1.6f), new Vector3(1, 1.2f, .8f));
        Make("Forward viewport", new Vector3(0, 1.8f, 3.3f), new Vector3(2.5f, 1.8f, .12f));
        Make("Hatch latch", new Vector3(-1.1f, 1.2f, -2.9f), new Vector3(.25f, .5f, .18f));
        Make("Pressure gauge", new Vector3(-.55f, 1.4f, .8f), new Vector3(.35f, .35f, .15f));
        Make("Reserve power switch", new Vector3(.45f, 1.2f, .8f), new Vector3(.25f, .4f, .2f));
        Make("Starter and ignition", new Vector3(1.05f, 1.2f, .8f), new Vector3(.35f, .4f, .2f));
        Make("Comms speaker", new Vector3(0, 1.8f, 1.7f), new Vector3(.7f, .2f, .12f));
        var warning = new GameObject("Launch status lamp").AddComponent<Light>(); warning.type = LightType.Point; warning.color = Color.red; warning.range = 2.5f; warning.intensity = 1.5f; warning.transform.position = new Vector3(0, 2.2f, .5f);
    }

    private static void Make(string label, Vector3 position, Vector3 scale) { var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = label; go.transform.position = position; go.transform.localScale = scale; }

    private void CreateHUD()
    {
        var canvasObject = new GameObject("Escape pod status HUD", typeof(Canvas), typeof(CanvasScaler));
        var canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var textObject = new GameObject("Pod status text", typeof(RectTransform), typeof(TextMeshProUGUI)); textObject.transform.SetParent(canvas.transform, false);
        statusText = textObject.GetComponent<TMP_Text>(); statusText.fontSize = 22; statusText.color = Color.white; statusText.alignment = TextAlignmentOptions.TopLeft;
        var rect = statusText.rectTransform; rect.anchorMin = new Vector2(.04f, .82f); rect.anchorMax = new Vector2(.96f, .98f); rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
    }

    private void SealHatch()
    {
        hatchSealed = true; pressure = .2f;
        SetStatus("HATCH SEALED — pressure climbing. 1: route reserve power to the starter.");
        StartCoroutine(Pressurize());
    }

    private IEnumerator Pressurize()
    {
        while (pressure < 1f && hatchSealed) { pressure = Mathf.MoveTowards(pressure, 1f, Time.deltaTime * .22f); yield return null; }
        if (hatchSealed) Debug.Log("CABIN PRESSURE GREEN — the empty ship sounds far away.");
    }

    private void RoutePower()
    {
        reserveRouted = true;
        SetStatus("RESERVE POWER ROUTED — hold 2 to try the ignition.");
        Debug.Log("Reserve power routed to starter. Cabin pressure stable.");
    }

    private IEnumerator AttemptLaunch()
    {
        engineAttempted = true;
        SetStatus("STARTER GRINDING… ENGINE CATCHES — LAUNCH LIGHT GREEN.");
        if (engineAudio && engineStart) engineAudio.PlayOneShot(engineStart);
        yield return new WaitForSeconds(2.5f);
        SetStatus("ENGINE STALL — launch indicator RED. The pod lurched but did not clear the ship.");
        if (engineAudio && engineStall) engineAudio.PlayOneShot(engineStall);
        engineFailed = true;
        Debug.Log("ENGINE CATCHES, THEN DIES. NO ESCAPE. E: key comms and listen to the carrier tone.");
    }

    private void CutComms()
    {
        commsCut = true;
        if (commsAudio && commsStatic) commsAudio.PlayOneShot(commsStatic);
        SetStatus("CARRIER TONE… STATIC… SIGNAL LOST. Wait, then press Enter for the declassified card.");
        Debug.Log("Comms cut completely. Case is alone. Canonical ending: Case survives; four casualties.");
    }

    private void ShowEnding()
    {
        endingShown = true;
        SetStatus("4 CASUALTIES. 1 SURVIVOR.\n\nCASE: [one exhausted line over static]\n\nTHE END");
        if (commsAudio && finalLine) commsAudio.PlayOneShot(finalLine);
        Debug.Log("4 casualties. 1 survivor. Case remains the sole survivor; no death beat occurs here.");
    }

    private void SetStatus(string message) { if (statusText) statusText.text = message; }
}
