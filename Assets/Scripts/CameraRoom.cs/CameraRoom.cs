using UnityEngine;

/// <summary>Procedural first-person camera-room beat. Attach to an empty scene object.</summary>
public sealed class CameraRoomScene : MonoBehaviour
{
    [SerializeField] private AudioSource radio;
    [SerializeField] private AudioClip helpStatic;
    [SerializeField] private AudioClip scareGasp;
    [SerializeField] private Transform player;
    [SerializeField] private float moveSpeed = 3f;
    private bool anomalyTriggered;
    private bool transitioned;

    private void Start()
    {
        if (!player && Camera.main) player = Camera.main.transform;
        MakeRoom();
        if (radio) radio.loop = false;
        Debug.Log("CAMERA ROOM: Darren — inspect the monitors and follow the signal.");
    }

    private void Update()
    {
        if (player)
        {
            float x = Input.GetAxisRaw("Horizontal"), z = Input.GetAxisRaw("Vertical");
            player.position += (player.right * x + player.forward * z) * moveSpeed * Time.deltaTime;
            if (Input.GetKeyDown(KeyCode.F)) ToggleFlashlight();
        }
        if (!anomalyTriggered && (Input.GetKeyDown(KeyCode.E) || (player && player.position.z > 3f))) TriggerAnomaly();
        if (anomalyTriggered && !transitioned && Input.GetKeyDown(KeyCode.Return))
        {
            transitioned = true;
            GameManager.Instance?.BeginHandoff("Armory", "Darren Watkins Jr. (FE)");
        }
    }

    private void MakeRoom()
    {
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube); floor.name = "Monitor room floor";
        floor.transform.position = new Vector3(0, -0.15f, 0); floor.transform.localScale = new Vector3(8, .3f, 12);
        for (int i = 0; i < 4; i++)
        {
            var monitor = GameObject.CreatePrimitive(PrimitiveType.Cube); monitor.name = "Security monitor " + (i + 1);
            monitor.transform.position = new Vector3(-2.7f + i * 1.8f, 1.8f, 4.7f);
            monitor.transform.localScale = new Vector3(1.5f, 1f, .12f);
        }
        var light = new GameObject("Darren flashlight").AddComponent<Light>();
        light.type = LightType.Spot; light.range = 18; light.spotAngle = 52; light.intensity = 3;
        if (player) light.transform.SetParent(player, false);
        light.transform.localPosition = new Vector3(.2f, -.1f, .35f);
        light.gameObject.SetActive(false);
    }

    private void ToggleFlashlight()
    {
        var light = GetComponentInChildren<Light>();
        if (light) light.enabled = !light.enabled;
    }

    private void TriggerAnomaly()
    {
        anomalyTriggered = true;
        if (radio && helpStatic) radio.PlayOneShot(helpStatic);
        if (radio && scareGasp) radio.PlayOneShot(scareGasp);
        Debug.Log("[RADIO STATIC] A figure crosses the monitor reflection. Press Enter to cut to Mateo in the Armory.");
    }
}
