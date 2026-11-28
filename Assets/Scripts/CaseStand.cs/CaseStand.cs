using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>Case's range encounter with physical XRI magazine insertion and slide-rack reload.</summary>
public sealed class CaseStand : MonoBehaviour
{
    [Header("XR physical reload")]
    [SerializeField] private XRGrabInteractable spareMagazine;
    [SerializeField] private Transform magazineWell;
    [SerializeField] private XRGrabInteractable slideGrab;
    [SerializeField] private Transform slideTransform;
    [SerializeField] private float rackDistance = .14f;
    [Header("Range")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip reloadClick, shot, wetGasp;
    [SerializeField] private BlackBoxDeathFX deathFx;
    private Vector3 slideHome;
    private bool previousMagHeld, previousSlideHeld, magInserted, slidePulled, chambered;
    private int keiHits;

    private void Start()
    {
        BuildRangeAndWeapon();
        if (slideTransform) slideHome = slideTransform.localPosition;
        Debug.Log("CASE STAND — Grab a magazine, seat it in the well, pull and release the slide; Space fires (R/E desktop reload).");
    }

    private void Update()
    {
        bool magHeld = spareMagazine && spareMagazine.isSelected;
        if (previousMagHeld && !magHeld) TrySeatMagazine();
        previousMagHeld = magHeld;

        bool slideHeld = slideGrab && slideGrab.isSelected;
        if (slideHeld && slideTransform && Mathf.Abs(slideTransform.localPosition.x - slideHome.x) >= rackDistance) slidePulled = true;
        if (previousSlideHeld && !slideHeld) ReleaseSlide();
        previousSlideHeld = slideHeld;

        // Keyboard fallback for a non-XR editor run; the XR path above remains the intended physical interaction.
        if (Input.GetKeyDown(KeyCode.R) && !magInserted) TrySeatMagazine();
        if (Input.GetKeyDown(KeyCode.E) && magInserted) { slidePulled = true; ReleaseSlide(); }
        if (Input.GetKeyDown(KeyCode.Space)) Fire();
    }

    private void BuildRangeAndWeapon()
    {
        Make("Range floor", new Vector3(0, -.2f, 0), new Vector3(12, .4f, 18));
        Make("Target gate", new Vector3(0, 1.4f, 7), new Vector3(7, 2.8f, .2f));
        for (int i = 0; i < 3; i++)
        {
            var kei = GameObject.CreatePrimitive(PrimitiveType.Capsule); kei.name = "Kei target " + (i + 1); kei.transform.position = new Vector3(-2.5f + 2.5f * i, 1, 6.4f); kei.transform.localScale = new Vector3(.65f, 1.2f, .45f);
        }
        Make("Range bench", new Vector3(0, .65f, 0), new Vector3(3, .12f, .8f));
        Make("Weapon receiver", new Vector3(0, 1.05f, .25f), new Vector3(.7f, .18f, .22f));
        magazineWell = new GameObject("Magazine well — seat magazine here").transform; magazineWell.position = new Vector3(0, .82f, .15f);
        if (!spareMagazine) spareMagazine = MakeGrabCube("Spare physical magazine", new Vector3(-.55f, .95f, .25f), new Vector3(.16f, .38f, .12f));
        if (!slideGrab) slideGrab = MakeGrabCube("Weapon slide — pull back and release", new Vector3(.18f, 1.13f, .25f), new Vector3(.32f, .1f, .17f));
        slideTransform = slideGrab.transform; slideHome = slideTransform.localPosition;
    }

    private XRGrabInteractable MakeGrabCube(string label, Vector3 position, Vector3 scale)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = label; go.transform.position = position; go.transform.localScale = scale;
        var body = go.AddComponent<Rigidbody>(); body.useGravity = false; body.mass = .15f;
        return go.AddComponent<XRGrabInteractable>();
    }

    private static GameObject Make(string label, Vector3 position, Vector3 scale)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = label; go.transform.position = position; go.transform.localScale = scale; return go;
    }

    private void TrySeatMagazine()
    {
        if (magInserted || !spareMagazine || !magazineWell) return;
        if (!spareMagazine.isSelected && Vector3.Distance(spareMagazine.transform.position, magazineWell.position) > .9f) { Debug.Log("Bring the magazine to the well, then release it."); return; }
        spareMagazine.transform.SetParent(magazineWell, true);
        spareMagazine.transform.localPosition = Vector3.zero; spareMagazine.transform.localRotation = Quaternion.identity;
        if (spareMagazine.TryGetComponent<Rigidbody>(out var body)) body.isKinematic = true;
        magInserted = true;
        if (audioSource && reloadClick) audioSource.PlayOneShot(reloadClick);
        Debug.Log("MAG SEATED — now grab the slide, pull it fully back, and let it spring forward.");
    }

    private void ReleaseSlide()
    {
        if (slidePulled && magInserted)
        {
            chambered = true;
            if (audioSource && reloadClick) audioSource.PlayOneShot(reloadClick);
            Debug.Log("SLIDE RELEASED — round chambered. Reload complete.");
        }
        else if (magInserted) Debug.Log("Slide travel was short; pull it fully back and release.");
        slidePulled = false;
        if (slideTransform) slideTransform.localPosition = slideHome;
    }

    private void Fire()
    {
        if (!chambered) { Debug.Log("Click. Empty chamber — complete the physical reload first."); return; }
        chambered = false;
        if (audioSource && shot) audioSource.PlayOneShot(shot);
        var target = GameObject.Find("Kei target " + (keiHits + 1));
        if (target) { if (deathFx) deathFx.FlashKeiHit(target.transform.position); Destroy(target); }
        keiHits++;
        Debug.Log("WHITE FLASH + UNSTABLE ENERGY SPARKS. Kei hit " + keiHits + "/3. Seat another magazine with R to reload.");
        magInserted = false;
        if (spareMagazine) { spareMagazine.transform.SetParent(null, true); if (spareMagazine.TryGetComponent<Rigidbody>(out var body)) body.isKinematic = false; }
        if (keiHits >= 3) Debug.Log("Range clear. The pod bay door is open — press Enter to continue.");
        if (keiHits >= 3 && Input.GetKey(KeyCode.Return)) GameManager.Instance?.LoadScene("Confrontation");
    }
}
