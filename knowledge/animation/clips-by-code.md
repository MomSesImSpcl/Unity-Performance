# Clips played by code: CrossFade, PlayableGraph, one-shot over a loop

Where it applies: C# code decides which animation plays (a state machine, behavior tree or ability), fades between clips, a hit, wave or reload clip over the walk, clips that come from data (weapons, emotes, downloaded content), an Animator Controller without transitions or no controller at all, `Animator.CrossFadeInFixedTime`, `PlayableGraph`, `AnimationMixerPlayable`, `AnimationLayerMixerPlayable`, `AnimationClipPlayable`, an animation that must run while the game is paused or at half speed.

## Which form: controller states, Playables or legacy Animation

- **All clips are known when you build**: an Animator Controller with one state per clip and no transitions, and [`CrossFadeInFixedTime`](#controller-without-transitions-crossfadeinfixedtime). No code of your own for fades, and blend trees, humanoid rigs and synchronized layers stay available. The first choice.
- **Clips arrive at run time** (weapon data, emotes, downloaded content), or a controller would only be a long list of states: a `PlayableGraph`, [below](#clipplayer-clips-with-fades-and-one-shots-on-a-playablegraph).
- **A controller for walking, plus single clips from data**: put the controller into the graph as `AnimatorControllerPlayable.Create(graph, controller)` on input 0 of the layer mixer, instead of the base clips. It keeps its blend trees and parameters.
- **The same states, other clips per weapon or character**: an `AnimatorOverrideController`, [assigned once at spawn](animator-binding.md#rebinding-churn).
- **One clip on a simple object, no fade** (door, fan, pickup): [the legacy `Animation` component](clip-compression-curves.md#update-and-layers) or a tween.
- **Do not mix the two ways of changing state.** Either arrows and parameters in the Animator window decide, or code does. With both, a transition undoes what the code just set.

500 generic characters with 30 bones, main thread above the empty frame, in ms (IL2CPP / CoreCLR):

| | controller | ClipPlayer (graph) | legacy Animation |
| --- | --- | --- | --- |
| one clip plays | 1.6 / 1.3 | 1.5 / 1.1 | 1.6 / 0.90 |
| all fade, all the time | 1.8 / 1.7 | 1.6 / 1.4 | 1.6 / 1.0 |
| one-shot over the loop, all the time | 2.4 / 1.9 | 1.7 / 1.5 | |
| create one character, in µs | 43 / 45 | 57 / 60 | 27 / 27 |
| garbage per fade, in B (CoreCLR) | 0 | 0 | 0 |

## Controller without transitions: CrossFadeInFixedTime

```csharp
static readonly int walk = Animator.StringToHash("Walk");
void Show(int state, float fade)
{
    if (state == shown) return;
    shown = state;
    animator.CrossFadeInFixedTime(state, fade, 0);
}
void OnDisable() => shown = 0;   // the Animator forgets its state too (keepAnimatorStateOnDisable is off)
```

- **Only when the state changes.** Called each frame with the same state, the fade begins anew each frame and the clip stands still.
- `CrossFadeInFixedTime` counts in seconds. `CrossFade` counts in shares of a clip length, so the same number is another time for each clip.
- **Interrupted fade**: the next one starts from the pose that is visible, without a jump.
- **One-shot (hit, wave, reload)**: a second layer with an Avatar Mask, weight 1 and an empty default state. Fade to the clip on layer 1, and back to the empty state when the clip is nearly over. The idle layer costs 0.66 / 0.55 ms for 500 characters.
- **The game does not ask the Animator when an attack is over.** End time, damage and cooldown come from your own [end times](../coding/ai-behavior.md#rules); the animation only shows them. Off screen it may stand still.
- Write Defaults decides what happens to bones that the new clip has no curves for: on, they go to the default pose; off, they stay where they are. The same setting on all states.

## ClipPlayer: clips with fades and one-shots on a PlayableGraph

```csharp
using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

// The clips of one character, chosen by code: one base clip at a time, and shots (hit, wave, reload) over it.
// The Animator has no controller. Call Step once per frame while Busy, and Dispose in OnDestroy.
public sealed class ClipPlayer : IDisposable
{
    PlayableGraph graph;
    readonly AnimationLayerMixerPlayable layers;                       // input 0: the base clips, then one layer per shot
    readonly AnimationMixerPlayable mixer;
    readonly AnimationClipPlayable[] bases, shots;
    readonly float[] baseWeight, shotWeight;
    int current = -1, shot = -1;
    float left, shotFade, shotEnd;

    public bool Busy { get; private set; }
    public float Speed { set => layers.SetSpeed(value); }              // Animator.speed does not reach the graph

    public ClipPlayer(Animator animator, AnimationClip[] baseClips, AnimationClip[] shotClips, AvatarMask shotMask)
    {
        graph = PlayableGraph.Create(animator.name);
        graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);         // a new graph runs on the audio clock, also while timeScale is 0
        layers = AnimationLayerMixerPlayable.Create(graph, 1 + shotClips.Length);
        mixer = AnimationMixerPlayable.Create(graph, baseClips.Length);
        layers.ConnectInput(0, mixer, 0, 1);
        bases = new AnimationClipPlayable[baseClips.Length]; baseWeight = new float[baseClips.Length];
        shots = new AnimationClipPlayable[shotClips.Length]; shotWeight = new float[shotClips.Length];
        for (int i = 0; i < bases.Length; i++)
        {
            bases[i] = AnimationClipPlayable.Create(graph, baseClips[i]);
            mixer.ConnectInput(i, bases[i], 0, 0);
        }
        for (int i = 0; i < shots.Length; i++)
        {
            shots[i] = AnimationClipPlayable.Create(graph, shotClips[i]);
            layers.ConnectInput(i + 1, shots[i], 0, 0);
            if (shotMask != null) layers.SetLayerMaskFromAvatarMask((uint)(i + 1), shotMask);
        }
        AnimationPlayableOutput.Create(graph, "Pose", animator).SetSourcePlayable(layers);
        graph.Play();
    }

    // Fades from what is visible now, also in the middle of another fade.
    public void Play(int clip, float fade)
    {
        if (clip == current) return;
        if (baseWeight[clip] == 0) Restart(bases[clip]);
        left = current < 0 ? 0 : fade;
        current = clip;
        Busy = true;
        if (left <= 0) Step(0);
    }

    // The fade must be shorter than half of the clip.
    public void PlayShot(int clip, float fade)
    {
        Restart(shots[clip]);
        shot = clip; shotFade = fade; shotEnd = shots[clip].GetAnimationClip().length - fade;
        Busy = true;
    }

    public void Step(float deltaTime)
    {
        float k = deltaTime >= left ? 1 : deltaTime / left;            // the same share of the way for all: the sum of the weights stays 1
        left -= deltaTime;
        Busy = k < 1;
        for (int i = 0; i < bases.Length; i++)
        {
            float to = i == current ? 1 : 0;
            if (baseWeight[i] != to) mixer.SetInputWeight(i, baseWeight[i] += (to - baseWeight[i]) * k);
        }
        for (int i = 0; i < shots.Length; i++)
        {
            float to = i == shot && shots[i].GetTime() < shotEnd ? 1 : 0;
            if (to == 0 && shotWeight[i] == 0) continue;
            layers.SetInputWeight(i + 1, shotWeight[i] = Mathf.MoveTowards(shotWeight[i], to, shotFade > 0 ? deltaTime / shotFade : 1));
            Busy = true;
        }
    }

    // One SetTime still fires the events between the old and the new time.
    static void Restart(AnimationClipPlayable clip) { clip.SetTime(0); clip.SetTime(0); }

    public void Dispose() { if (graph.IsValid()) graph.Destroy(); }
}
```

```csharp
void Awake() { clips = new ClipPlayer(GetComponent<Animator>(), baseClips, shotClips, upperBody); clips.Play(Idle, 0); }
void Update() { if (clips.Busy) clips.Step(Time.deltaTime); }     // hundreds of characters: one loop over all of them instead
void OnDestroy() => clips?.Dispose();
```

- The same shot again while it is visible jumps back to its start. If it has to fade into itself (fast hits), add the clip twice and take turns.
- `Speed` slows or stops one character (hit stop, frozen enemy). Multiply the `deltaTime` for `Step` by it too.

## Rules for a PlayableGraph of your own

- **One graph per character, made once with all its clips connected.** Connecting a clip later [binds the character again](animator-binding.md#rebinding-churn): with 500 characters in one frame 18 / 14 ms, against 0.23 / 0.10 ms for a changed weight.
- **Clips at weight 0** cost for 500 characters: 0.25 / 0.082 ms for 4 connected clips, 0.56 / 0.27 ms for 11 (not connected: nothing above the noise of about 0.1 ms). An idle layer for a one-shot costs 0.27 / 0.33 ms.
- **The weights of an `AnimationMixerPlayable` must add up to 1**, also in the middle of an interrupted fade. Below 1 the rest is filled with the default pose, above 1 the poses add up. Move all weights by the same share of the way to their target, as `Step` does; one line per clip (`MoveTowards`) breaks the sum.
- **A bone without a curve in the visible clip** goes to its default pose, as long as another clip of the graph has a curve for it. Give all base clips of a character curves for the same bones.
- **Leave the controller slot of the Animator empty.** With a controller in it the graph wins, but both are worked out: 2.9 / 2.7 ms instead of 1.2 / 1.1 ms for 500 characters.
- **A character that stands in the last pose of a finished clip** still costs 1.2 / 0.93 ms for 500. `graph.Stop()` brings it to 0.012 / 0.038 ms, and the pose stays. `graph.Play()` goes on from there.
- **Destroy the graph with the character.** Nothing else does it: a graph whose character is gone goes on playing, and a release player says nothing about it. `OnDestroy` runs only for objects that were active once, so create the graph in `Awake`, never from outside on an inactive object.
- Set the source playable of the output after it has been created. With an empty source nothing plays and nothing is reported.
- An Avatar Mask is copied into the layer: after a change to the mask call `SetLayerMaskFromAvatarMask` again.
- Additive layer (`SetLayerAdditive`): the pose that counts as "no change" is the first frame of the clip itself, unless the Editor stored another one with `AnimationUtility.SetAdditiveReferencePose`.

## Time, speed, events and culling in a PlayableGraph

- **`Animator.speed` does not reach the graph.** `SetSpeed` on the root playable slows everything below it.
- **`AnimatorUpdateMode.UnscaledTime` does not reach it either.** A graph on game time stood still at `timeScale` 0 with it. For menus and paused games: `graph.SetTimeUpdateMode(DirectorUpdateMode.UnscaledGameTime)`.
- **`SetTime` fires the Animation Events between the old and the new time.** Call it twice with the same value to jump without them.
- **Events of a clip at weight 0**: none, although its time runs on. From the smallest weight on they fire. In a fade both clips fire theirs, so footsteps can double: let the receiver ignore a second call within a short time.
- **`IsDone()` of an `AnimationClipPlayable` stays false after the end**, until you give it a length: `clip.SetDuration(animationClip.length)`. Or compare `GetTime()` with the length.
- **`GetTime()` of a looping clip grows on**; it does not start again at 0.
- **Out of view** a graph behaves like a controller: with Cull Update Transforms time and events go on and only the bones stand still, with Cull Completely all three stop ([culling modes](animator-cost.md#update-only-when-visible)).

## Open only if

- the cost of rigs, layers, constraints or crowds: [Animator cost](animator-cost.md)
- a character is pooled, enabled and disabled, or gets clips or bones at run time: [binding](animator-binding.md)
- a state machine decides which clip plays: [state machines](../coding/state-machines.md)
