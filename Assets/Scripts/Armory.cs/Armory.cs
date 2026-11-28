using UnityEngine;

/// <summary>Armory search and chase sequence. Mateo has no usable firearm here.</summary>
public sealed class ArmoryScene : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip footsteps, keiChant, staticCut;
    [SerializeField] private Transform player;
    private bool searchedA, searchedB, chase, doorReleased, handedOff;
    private float chaseSeconds;

    private void Start()
    {
        if (!player && Camera.main) player = Camera.main.transform;
        BuildArmory();
        Debug.Log("ARMORY: Search either locker, then run to the crew door. No weapon is available.");
    }

    private void Update()
    {
        if (player) player.position += (player.right * Input.GetAxisRaw("Horizontal") + player.forward * Input.GetAxisRaw("Vertical")) * 3f * Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Alpha1)) { searchedA = true; Debug.Log("Locker A: flashlight only."); }
        if (Input.GetKeyDown(KeyCode.Alpha2)) { searchedB = true; Debug.Log("Locker B: empty. Search complete."); }
        if (!chase && (Input.GetKeyDown(KeyCode.E) || (player && player.position.z > 2f))) BeginChase();
        if (chase)
        {
            chaseSeconds += Time.deltaTime;
            if (!doorReleased && Input.GetKeyDown(KeyCode.E)) { doorReleased = true; Debug.Log("Crew door released. Press Enter to cross."); }
            if (doorReleased && Input.GetKeyDown(KeyCode.Return) && !handedOff)
            {
                handedOff = true;
                if (audioSource && staticCut) audioSource.PlayOneShot(staticCut);
                GameManager.Instance?.BeginHandoff("LowerDeck", "Mateo O. Algo (MS)");
            }
        }
    }

    private void BuildArmory()
    {
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube); floor.name = "Armory floor"; floor.transform.position = new Vector3(0, -.2f, 0); floor.transform.localScale = new Vector3(6, .4f, 12);
        CreateLocker("Jammed locker", new Vector3(-2, 1, 1)); CreateLocker("Empty locker", new Vector3(2, 1, 1));
        var rack = GameObject.CreatePrimitive(PrimitiveType.Cube); rack.name = "Stripped weapon rack (no pickups)"; rack.transform.position = new Vector3(0, 1.1f, 3); rack.transform.localScale = new Vector3(3, 1.4f, .2f);
        var door = GameObject.CreatePrimitive(PrimitiveType.Cube); door.name = "Crew door"; door.transform.position = new Vector3(0, 1.2f, 5.5f); door.transform.localScale = new Vector3(2, 2.4f, .2f);
    }

    private static void CreateLocker(string label, Vector3 position)
    {
        var locker = GameObject.CreatePrimitive(PrimitiveType.Cube); locker.name = label; locker.transform.position = position; locker.transform.localScale = new Vector3(1, 2, .65f);
    }

    private void BeginChase()
    {
        chase = true;
        if (audioSource)
        {
            if (footsteps) audioSource.PlayOneShot(footsteps);
            if (keiChant) audioSource.PlayOneShot(keiChant);
        }
        Debug.Log("HELP! THE KEIS ARE CHASING ME! — KEIS KEIS KEIS! O. ALGO! O. ALGO! Run; press E at the crew-door release.");
    }
}
