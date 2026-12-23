# Bars, cooldowns, loading arcs and damage overlays

Start from a sample (Package Manager > Shader Graph > UGUI Shaders or UI Toolkit Shaders): Gradient Bar, Progress Circle, Dial Meter, SciFi Meter, Aqua Meter, Fantasy Meter (glass ball with liquid), Simple Loading, Fancy Loading; Sub Graphs Ring Segments and Circle Segments. The uGUI component **Meter** and the UI Toolkit **MeterBinding** write `_MeterValue` (0 to 1), read by the Sub Graph MeterValue. Tint and fade: [UI controls](ui-controls.md).

`p` = position from the center in UI units, `px` = `fwidth(p.x)`, `t` = time.

**Bar with a delayed damage part**
```hlsl
float x = p.x / _RectSize.x + 0.5;                              // 0 left, 1 right
float fill = saturate((_MeterValue - x) * _RectSize.x / px + 0.5);
float late = saturate((_Delayed - x) * _RectSize.x / px + 0.5); // C#: waits 0.4 s, then follows
float3 c = lerp(_Track, _DamageColor, late);
c = lerp(c, lerp(_Low, _High, smoothstep(0.2, 0.5, _MeterValue)) * lerp(0.8, 1.15, uv.y), fill);
float tick = abs(frac(x * _Count + 0.5) - 0.5) * _RectSize.x / _Count;  // units to the next tick
c *= lerp(0.55, 1, saturate(tick / px - 0.5));
```
C#: `if (Time.time > hitTime + 0.4f) delayed = Mathf.MoveTowards(delayed, value, 0.6f * Time.deltaTime);`. When healing, set `_Delayed` first and let the value follow. Damage part pale yellow (1 0.85 0.55), track 0.09 0.10 0.13. The mask is a rounded box; the fill needs no round end of its own. Below 0.25 pulse the fill by `0.8 + 0.2 * sin(t * 9)`.

**Cooldown over an icon** (clockwise from the top)
```hlsl
float turn = frac(atan2(p.x, p.y) / 6.28318);               // 0 top, 0.25 right
float edge = (turn - _Elapsed) * 6.28318 * length(p) / px;  // pixels along the arc
float dark = _Elapsed >= 1 ? 0 : saturate(edge + 0.5);      // the part still waiting
float hand = _Elapsed <= 0 || _Elapsed >= 1 ? 0 : 1 - saturate(abs(edge) - 1);
c = c * lerp(1, 0.25, dark) + 0.8 * hand;
```
Ready: one white flash 0.5 falling to 0 in 0.2 s. Show the seconds as text too.

**Loading arc with head and tail**
```hlsl
float r = length(p), head = frac(t * 0.8);
float behind = frac(head - atan2(p.x, p.y) / 6.28318);      // 0 at the head, grows backwards
float ring = saturate(0.5 - (abs(r - _Radius) - _Width * 0.5) / px);
float2 h; sincos(head * 6.28318, h.x, h.y);
float cap = saturate(0.5 - (length(p - h * _Radius) - _Width * 0.5) / px);
float arc = max(ring * pow(1 - behind, 1.5), cap);
float alpha = max(arc, ring * 0.12);                        // faint full ring below
```
Width 0.12 of the diameter. Progress ring: `ring * (turn < _Value)` with the soft edge of the cooldown, plus caps at both ends.

**Liquid orb**: circle mask; surface `y = value + 0.02 * sin(p.x * 9 + t * 2) + 0.01 * sin(p.x * 17 - t * 3)`; a second, lighter wave behind it; rim darker, one highlight at the top left. Scale the waves to 0 near empty and full.

**Damage overlay on the screen edge** (full-screen Image, input off): `v = smoothstep(0.55, 1.1, length((uv - 0.5) * 2))`; color (0.5, 0, 0.02), `alpha = v * 0.7 * _Hurt`, `_Hurt` 1 to 0 in 0.5 s; at low health hold 0.35 with a slow heartbeat. On a portrait: tint like [sprite color](sprite-color.md) and shake the rect by 4 units for 0.15 s.

Traps: test values 0 and 1; `atan2` jumps at the top, so never use `fwidth(turn)`; a wide rect needs `p` in units, not in 0 to 1, or circles become ovals.

More: [SDF shapes](../shader-techniques/sdf-shapes.md), [arcs](../shader-techniques/polygon-shapes.md), [templates](../shader-authoring/templates.md).
