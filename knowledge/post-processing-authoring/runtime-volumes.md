# Runtime profiles, overrides and clean restoration

Unity 6.7; namespaces UnityEngine.Rendering and UnityEngine.Rendering.Universal. Choose whether a script owns a dedicated profile or temporarily modifies a borrowed Volume. Do not mutate a shared project asset for player-local feedback.

**Create an owned runtime Volume:** create GameObject on the intended Volume layer → AddComponent<Volume> → isGlobal=true, chosen priority, weight=0 → create VolumeProfile → assign as this dedicated Volume's profile → add only required components. Cache component references once.

```csharp
VolumeProfile owned = ScriptableObject.CreateInstance<VolumeProfile>();
volume.profile = owned;
Vignette vignette = owned.Add<Vignette>();
vignette.intensity.Override(0.25f); // value + overrideState
vignette.color.Override(Color.red);
volume.weight = 0f; // event envelope drives this later
```

This is a setup fragment, not a complete MonoBehaviour lifecycle. On cleanup detach/disable the dedicated Volume, release/destroy its owned component instances and profile, then its GameObject; never destroy borrowed asset components. [Lifetimes](effect-lifecycles.md). Use Destroy at runtime; Editor-only probes/generators may use DestroyImmediate appropriately.

**Existing Volume:** `volume.profile` lazily instantiates a profile/component clone, affecting only that Volume; cache it rather than repeatedly asking as a lookup strategy. `sharedProfile` directly references the shared asset. A clone assigned to a Volume still affects every camera that sees that Volume. Don't assume per-camera isolation from the word instance.

**Override update:** `profile.TryGet(out ColorAdjustments grade)` during setup; handle missing component explicitly. `grade.saturation.Override(-30f)` sets overrideState; changing `.value` alone does not enable a disabled override. For a borrowed parameter record value **and overrideState**, plus component active/Volume weight if changed, and restore only the state you own.

**Animate:** normalized event time → smooth envelope → dedicated Volume weight or cached numeric parameter. Use unscaled time when the effect must continue during pause/hit stop. Clamp endpoints and set exact neutral on completion/cancel/retrigger. Do not restore an old snapshot over a newer overlapping effect; resolve concurrent requests in one bounded owner. [Effect policy](effect-lifecycles.md).

For two environments, blend their **numeric overrides** with two Volumes/priorities or animate one owned profile. Texture/enum switches need a separate transition strategy. Camera-specific stacks are rendered outputs, not the source profile to edit each frame. [Volumes](volumes.md).

Source: core 17.7 Volume.profile and VolumeProfile; [6.7 overrides](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volume-overrides). [Existing lifecycle/performance](../post-processing/postfx-cpu-side.md).
