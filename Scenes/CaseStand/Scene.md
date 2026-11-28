# Case's Stand — Scene 5

> **Playable:** Case D. Baker (CDR) · **Ship:** Atlas V 451 · **Build:** Unity WebGL, desktop first; VR hands are an optional input layer. This is the last survival scene before the confrontation.

## The room

Build the range as a straight, readable lane inside the escape-pod bay. Put the player start behind a waist-high equipment cart. In order from the player: two waist-high cover ribs, a lit target gate, then the dark pod approach. Keep the escape pod door visible the whole time as the destination. Red emergency strips mark the safe path; the Kei silhouettes stay beyond the gate until their wave cue. Use a low hum, visor waveform, radio hiss and distant hull knocks. No gore props, wounds or body close-ups.

**Hierarchy pass:** `CaseStand` → `PlayerRig` (desktop camera / optional XR Origin, flashlight, visor waveform), `Range` (floor, cover ribs, target gate, pod door), `Weapon` (grip, slide, magazine well, sights, muzzle flash), `SpareMagazines` (belt holsters), `KeiWaveDirector`, `RadioCaptions`, `BlackBoxDeathFX`, `CartoonDeathFX` (disabled by default), `SceneExit`.

## Play it

I come to behind the cart. The radio coughs: **“I GOT A GUN! RELOADING!”** That's not a tutorial popup; that's Case clocking that he's the only one left with a gun. Find the pistol on the cart, grip it, and line up the sights. The lane teaches the aim on one distant light, then the first Kei closes in. Fire at the Kei to stop it; each hit is a sharp white flash and the Kei breaks apart into unstable energy sparks. The sparks fade; don't leave a corpse or injury behind.

Three pressure beats: one Kei tests the lane, a second comes from the side gap while the player crosses cover, then the last rush blocks the pod approach. Give each wave a clean audio tell and a breath between attacks. The goal is **reach the pod**, not clear every corner. Cover buys time; it never locks the player in place. When the final wave is broken, light the red path to the pod and open the door. Crossing the threshold hands control to `Confrontation`.

## Reload is a physical job

Start with one loaded magazine and two spares on the belt; use an 8-round magazine for this build. Never reload on a button press. Desktop: hold the interact/grab control on the magazine to pull it from the belt, move it to the pistol's magazine well, and release only when it seats. VR: grab the mag with either hand, bring it to the well, and push it home. A wrong angle bounces it back—no invisible magnet snap. Then grab the slide with the support hand, pull it fully rearward and let go to rack the chamber. Only after that is the weapon ready. Empty, missing mag, or uncocked slide each has its own readable click / hand pose; captions and haptics confirm a successful step. No timer penalty during this reload beat, and don't consume a spare until it seats.

## Black-box death (canon)

The injury itself never hits the screen. On a lethal hit, hard cut to black with a wet gasp. Keep blood sparse: one small dark splat on the hit and behind the black box, followed by a few trailing drips. **No spray, no buckets, no visible wound.** Never show the injury or linger on the splat. In this scene Case is the survivor, so a lethal fail state cuts out and offers a quiet restart; it does not add a casualty to canon.

## Optional cartoon flavor

When the player explicitly selects the goofy variant, keep it blood-free: the Kei whiffs and rattles like a cartoon skeleton; a rubbery limb yeets the crew member off-screen; a **“SPLAT”** comic bug pops over a trail of green neon goo. It is a separate toggleable presentation, not mixed into the canon black-box version, and the result stays readable without gore.

## Done when

- Desktop and VR both let the player grab, seat and rack the magazine by hand; firing is impossible until the rack is complete.
- A player can reach the pod without a forced kill, and the door reliably loads the next scene.
- Case's white-flash / unstable-sparks hit read clearly; black-box and cartoon variants never blend.
- Captions include the reload line and every gameplay-critical audio tell; visor waveform reacts to radio, screams and shots.
