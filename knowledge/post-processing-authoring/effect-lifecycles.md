# Effects that start and end: curves, overlap, clean end

Unity 6.7 / URP 17.7. A one-second effect with a good curve beats a strong one that is just switched.

**Shape**: up fast, hold short, down slow. Reaction to the player (hit, dash): up in 0.02 to 0.05 s. State (poison, underwater): 0.3 s. Mood (new area): 1.5 to 3 s.

```csharp
// strength 0..1 of a one-shot
static float Envelope(float age, float up, float hold, float down)
{
    if (age < up) return age / up;
    float t = Mathf.Clamp01((age - up - hold) / down);
    return (1f - t) * (1f - t);
}
```
Pulse that starts and ends at 0: `Mathf.Sin(Mathf.PI * Mathf.Clamp01(age / length))`.

**Clock**: hit and slow-motion effects use `Time.unscaledDeltaTime`, because a hit stop or slow motion changes `Time.timeScale`. That clock also runs on during pause: skip their step while the game is paused, or a hit fades behind the pause menu. Ask the project's pause flag, not `Time.timeScale == 0`, which is also true in a [hit stop](../game-feel/hit-stop-time.md). Effects of the menu itself always run unscaled; weather and states that should stop in pause use `Time.deltaTime`.

**The same effect again while it runs**: restart the age but never jump down: `strength = Mathf.Max(current, Envelope(age, ...))`. Ten hits per second must not flash ten times.

**Different effects together**

| Combination | Rule |
| --- | --- |
| Two hits | the stronger one |
| Low health + hit | own Volumes, or `max`; never add |
| Poison + frost | own Volume each; higher priority wins |
| Slow motion + damage | both; they use different settings |
| Anything + pause | pause last, priority 200 |
| Cutscene | fade all player effects to 0 before it starts |

**Never "save the old value, change it, put it back"**: with two effects at once the wrong value stays forever. Give each effect its own Volume and move only its weight: [from code](runtime-volumes.md).

**Clean end**, for every effect:
- exactly 0 at the end (`MoveTowards`, not `Lerp(x, 0, 0.1f)`, which never arrives and keeps the pass running),
- reset in `OnDisable`: death, scene change, disabled object, object pool,
- global shader values (`_Event`) belong to nobody: whoever sets them sets them back,
- own materials, textures and profiles: `Destroy` in `OnDestroy`, `CoreUtils.Destroy` in renderer features,
- `Create()` of a renderer feature runs many times in the Editor: check before creating again.

**Domain Reload off** (Enter Play Mode options): static fields keep the last strength; reset them with `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`.

Test: trigger twice in 0.1 s; pause in the middle; die in the middle; load a scene in the middle. After each one the picture must be neutral.
