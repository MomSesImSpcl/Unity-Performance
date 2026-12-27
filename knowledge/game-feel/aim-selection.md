# Aim and selection: stick dead zones, response curves, sensitivity, aim assist, target picking, snapping

Open when the player points at something: camera or crosshair by stick, mouse or finger, lock-on, automatic target choice, the object an "interact" button uses, snapping to places.

## Stick: dead zone and response curve

- **One dead zone, by distance from the center (radial).** The Input System already applies one to sticks: 0.125 to 0.925, rescaled to 0 to 1 [engine]. A second one in code eats fine movement. A dead zone per axis pulls slow diagonal movement onto the axes; use it only where that is wanted (menus, grids).
- **Response curve on the length, never per axis**, or directions bend. Small deflection stays fine, the outer range turns fast.

```csharp
// after the dead zone; exponent 1 = straight, 2 = finer around the center
private static Vector2 Curve(Vector2 stick, float exponent)
{
    float length = stick.magnitude;
    return length > 0f ? stick * Mathf.Pow(length, exponent - 1f) : stick;
}
```

  Exponent 1.5 to 2 for aiming [start]: half deflection then gives 35 to 25 % (calculated). Walking speed: 1 to 1.5. A straight curve feels twitchy, which some driving games want.
- **Time**: stick turn = degrees per second × `Time.deltaTime`. Mouse delta is already the way since the last frame [engine]: multiplied by a frame time it changes sensitivity with the frame rate. So at `Time.timeScale` 0 the stick stops and the mouse goes on turning the view: switch the action map in pause ([why](input-response.md#pause-focus-map-change)). In slow motion `unscaledDeltaTime` keeps the stick as fast as the mouse.
- Turn the camera in `Update` or `LateUpdate`; `FixedUpdate` does not run in every frame. No smoothing on the mouse; if the picture stutters, look at the frame times.

## Sensitivity settings

- Per device, horizontal and vertical apart, from half to one and a half times the default at least. Inverted axes for both. Extra inputs such as gyro can be switched off. Every action works with digital input, and none needs two sticks at once.
- Zoom: multiply sensitivity by `tan(zoomed / 2) / tan(normal / 2)` of the field of view, so that things near the crosshair move over the screen equally fast (calculated: 60 to 30 degrees gives 0.46). Offer the factor as a slider of its own.

## Aim assist: which kinds work, how much

- In shooter experiments with cover and several targets, two kinds helped in many situations: **bending the shot a little toward the target** and **a larger area that counts as a hit**. Other kinds were too noticeable or failed outside the target range [study, abstract]. If the game gets assist, begin with these two and tune in real levels.
- **Help the aim, do not take it over.** Outside games, mild pointer help kept the feeling of control, medium and strong help lowered it [study, read in a review]. No turning of the camera without input.
- Larger hit area: not with larger colliders, so that the body still collides correctly, but with a `Physics.SphereCast` after the exact ray missed. Its layer mask holds only targets, or the sphere stops at the floor; then a ray to the hit point, and a wall between is a miss. It does not see colliders that the sphere already touches at its start [engine]: use the exact ray up close. Radius up to half the target's width [start].
- Strongest with sticks and touch, weak or off with a mouse [taste]. Assist sized to the delay won back part of the aim that delay costs [study, abstract]: useful for television and streaming.
- Single player only: The Last of Us Part II counts a shot as a possible hit when the crosshair was on the target in one of the last frames the player saw (up to 3 at 30 frames per second), and rounds a nearly sure hit up to sure.
- **Say that it exists**: a setting with levels. Telling players did not spoil the fun [study, abstract]. Tell it to the player who gets it, not to the opponent: in a dance game for two, help that both saw lowered the self-esteem of the weaker one [study, abstract].

**Multiplayer.** Aim assist is a rule there: the same options for everyone, chosen by the designer, not added as polish. It works on the client before the shot; the server judges the shot with its own positions and limits: [hits over the network](../coding/movement-hits.md#hits). No hit from past frames of your own.

## Picking one of several targets (lock-on, interact button, auto-aim)

1. Candidates: in range and in front, from the list of living, active targets that the game already keeps, or an overlap query: [nearest and in range](../coding/physics.md#nearest-in-range-neighbours-physics-query-or-own-loop).
2. Cost: angle to the look or stick direction first, distance second. Nearest alone ignores where the player looks.
3. The current target gets a discount, in cost and in the limits: two equal targets with 5 % noise otherwise swap in every second frame, and one at the edge of the range flickers. A discount of 10 % ended the swapping (calculated).
4. Check line of sight for the best one only; if it is blocked, pick again without it.

```csharp
private Transform Pick(List<Transform> targets, Transform current, Vector3 eye, Vector3 look)
{
    Transform best = null;
    float bestCost = float.MaxValue;
    for (int i = 0; i < targets.Count; i++)
    {
        Vector3 to = targets[i].position - eye;
        float distance = to.magnitude;
        float angle = Vector3.Angle(look, to);
        float share = targets[i] == current ? 1f - _keep : 1f;      // _keep 0.25 [start]
        if (distance * share > _range || angle * share > _maxAngle) continue;
        float cost = share * (angle / _maxAngle + 0.5f * distance / _range);
        if (cost >= bestCost) continue;
        bestCost = cost;
        best = targets[i];
    }
    return best;
}
```

- **Show the choice before the press**: outline, marker or prompt on the target ([outlines](../shader-recipes/outlines-selection.md)). The press then uses exactly the one that was shown, even if the choice changes in the same frame.
- Fix the target for the length of an attack or animation. A lost lock stays for 0.2 to 0.3 s behind a thin obstacle [start].
- Switch lock-on by stick direction on the screen, with one switch per deflection: the stick must come back to the center first.
- Rank by meaning where the player expects it: talk before loot, quest item before crate; an enemy who attacks before one who sleeps. Two uses at the same place: two buttons, or a list.

## Snapping and small things

- Snap when the result is within the tolerance and the player lets go or slows down; leave only beyond a larger distance than the one that caught it (1.5 times [start]). Show the snapped place before the release.
- Snapping must be refusable: a modifier or pulling on. It never moves to a place that costs something or does harm.
- Movement toward a ledge, ladder or cover: small corrections across the direction of the player, never against it.
- **Small targets**: enlarge what reacts, not what is drawn; sizes for fingers: [touch](input-response.md#touch). With several under a finger take the nearest center. For things in the world use the sphere cast from above.
- Off-center characters disturb stick aiming; re-center when the player aims: [camera](camera.md).

## Check

Two targets side by side and one behind the other; target dies, hides or goes to the pool while locked; stick released from full deflection (no jump back); 30 and 144 frames per second give the same turn; all assists off: still playable? More: [check](check-feel.md).

Open only if: press, hold, buffer, delay: [input response](input-response.md).

Sources: Input System 6.7 manual, https://docs.unity3d.com/Packages/com.unity.inputsystem@6.7/manual/index.html; abstracts: Vicencio-Moreira et al., 2014, https://doi.org/10.1145/2556288.2557308, Depping et al., 2016, https://doi.org/10.1145/2858036.2858156, Gerling et al., 2014, https://doi.org/10.1145/2556288.2556963, Ivkovic et al., 2015, https://doi.org/10.1145/2702123.2702432; Limerick, Coyle, Moore, review of agency, 2014, https://doi.org/10.3389/fnhum.2014.00643; Mattson, Improving ranged combat in The Last of Us Part II, GDC 2024, https://media.gdcvault.com/gdc2024/Slides/GDC+slide+presentations/Mattson_Derek_ASecondShot_Notes.pdf; Xbox Accessibility Guideline 107, https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/107; Nesky, 50 Camera Mistakes, GDC 2014, https://gdcvault.com/play/1020460/50-Camera; Swink, Game Feel, chapter 7.
