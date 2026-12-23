# Status effects: poison, frost, fire, drunk, fear, stealth

Unity 6.7 / URP 17.7. One state = one color plus one movement or texture. If two states share both, players confuse them.

| State | Grade (Volume, blended by weight) | Second cue |
| --- | --- | --- |
| Poisoned | temperature 10, tint -40, contrast 10 | Lens Distortion ±0.12 as a sine, 0.4 per second |
| Burning | temperature 35, bloom +0.4, vignette `#7A2400` 0.35 | heat haze at the lower border: [distortion](../post-processing-authoring/distortion.md) |
| Frozen | temperature -40, saturation -30 | frost from the border (below), slower motion |
| Drunk, dizzy | saturation 12, bloom 0.8 | screen waves 0.004 to 0.015, focus that drifts by 2 s |
| Fear | saturation -45, exposure -0.4, vignette 0.45 | vignette that breathes with the heartbeat, 1.2 per second |
| Rage | contrast 25, temperature 20, vignette `#500000` 0.3 | slight zoom, field of view -4 |
| Stealth | saturation -40, temperature -15, exposure -0.2 | only the borders change; enemies keep their color |
| Holy, power-up | bloom +0.8, tint `#FFE9B0`, exposure +0.3 | 0.5 s only, then 30 % of it |
| Fainting | exposure to -4, blur ([pause blur](menu-blur.md)) | two slow blinks: [iris transition](transitions.md) |

**Timing**: in over 0.3 s, out over 0.6 s, both smooth. The state may last minutes, so after 2 s fall back to about half the strength; the icon in the UI carries the rest.

**Several at once**: one Volume per state with its own weight. Same parameters do not add up: the Volume with the higher priority wins by its weight. Give the more dangerous state the higher priority.

**Frost** in the [PostEffect template](conventions.md):

```hlsl
// Before post
float3 Effect(float2 uv)
{
    float2 p = Centered(uv);
    float reach = length(p) + 0.35 * (Noise(p * 6) - 0.5) + 0.2 * (Noise(p * 24) - 0.5);
    float ice = smoothstep(1.05 - 0.6 * _Strength, 1.3 - 0.6 * _Strength, reach + 0.2) * _Strength;
    float2 bend = float2(Noise(p * 45), Noise(p * 45 + 9)) - 0.5;
    float3 color = Source(uv + bend * 0.035 * ice);
    float grain = 0.55 + 0.45 * Noise(p * 70);
    return lerp(color, float3(0.5, 0.72, 0.95) * grain, ice * 0.75);
}
```
Strength 0.4 is a cold corner, 1 leaves only the middle free. Let it grow over 2 to 4 s; melting is faster than freezing.

- Too strong to play: halve the second cue first; movement tires more than color. Give waves and distortion an off switch.
- State does not end: weight must reach exactly 0 on death, scene change and respawn: [lifetimes](../post-processing-authoring/effect-lifecycles.md).
