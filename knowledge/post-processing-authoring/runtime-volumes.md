# Change looks from code

Unity 6.7 / URP 17.7. Namespaces `UnityEngine.Rendering`, `UnityEngine.Rendering.Universal`.

**Best way for events**: a Volume in the scene with a saved profile, weight 0; code moves only the weight. The artist tunes the values, nothing has to be restored, and builds keep the shader parts.

```csharp
[SerializeField] Volume volume; // global, priority 100, own profile
float target;
public void Show(bool on) => target = on ? 1f : 0f;
void Update() => volume.weight = Mathf.MoveTowards(volume.weight, target, Time.unscaledDeltaTime / (target > volume.weight ? 0.15f : 0.4f));
```

**One value, such as focus distance**
```csharp
DepthOfField focus;
void Awake() { if (!volume.profile.TryGet(out focus)) enabled = false; } // once, not per frame
void Aim(float meters) => focus.focusDistance.Override(meters);
```
- `Override(x)` sets the value and its check box. `.value = x` alone does nothing while the box is off.
- `volume.profile` makes a copy for this Volume at the first call; destroy it in `OnDestroy` (`Destroy(volume.profile)` plus its components). `sharedProfile` is the asset: changes in the Editor stay after Play mode.
- A copy is per Volume, not per camera: every camera that sees the Volume sees the change.
- In Editor scripts use `sharedProfile` and a saved asset: [set-up](pipeline-setup.md).

**Works in the Editor, missing in the build.** With *Strip Unused Post Processing Variants* on (Project Settings > Graphics > URP; on in the URP template) the build keeps Bloom, Tonemapping, Film Grain, Depth of Field, Motion Blur, Panini, Chromatic Aberration and Lens Distortion only if a profile **below Assets** uses them actively. A profile made in code, or one with Intensity 0 that a script raises later, does not count. Fix: keep one profile with every effect at its real value (the weight-0 Volume above does it), or switch the setting off.

**Profile made in code** (tools, mods):
```csharp
VolumeProfile owned = ScriptableObject.CreateInstance<VolumeProfile>();
var vignette = owned.Add<Vignette>(); // throws if it is already there
vignette.intensity.Override(0.35f);
volume.profile = owned;               // destroy it, and its components, with the object
```

**Several events at once**: one owner per Volume. Do not save the old values and put them back at the end: the second event would restore the values of the first. One Volume per kind of event, or one script that takes the strongest request: [lifetimes](effect-lifecycles.md).

**Which name?** Inspector and code differ in places: Exposure = `ExposureVolume.fixedExposure`; Gaussian Start, End, Max Radius = `gaussianStart`, `gaussianEnd`, `gaussianMaxRadius`; AgX Contrast, Mid Grey = `agxContrast`, `agxMidGrey`; Lens Dirt texture = `dirtTexture`; grain type = `FilmGrainLookup`; bloom filter = `BloomFilterMode`.

Teardown, allocation and update cost: [CPU side](../post-processing/postfx-cpu-side.md).
