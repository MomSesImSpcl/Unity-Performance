# Coins, gems and XP travelling to a UI counter

ID: fx.ui-collection. Family: UI/rewards. Keywords: coin burst, pickup attraction, reward counter, gem collection. [Conventions](reading-recipes.md); suggested 8–12 decorative coins, 0.6–1 s travel, reference-resolution Canvas. Assets: project-owned coin/gem sprites, optional star. Prefer pooled UI Images for a few exact target trajectories. More than about 50 icons, or several bursts at once: [one graphic that draws them all](#one-maskablegraphic-for-all-icons).

Ordinary ParticleSystemRenderer does not integrate with Overlay Canvas sorting, layout or masks. Choices: pooled RectTransform Images, a compatible particle-to-Canvas adapter, or camera/world particles composited intentionally with Screen Space Camera/World Space Canvas. The inspected ParticleEffectForUGUI renderer bakes particle/trail meshes into CanvasRenderer through MaskableGraphic; this has mesh-bake/UI cost and is not built-in renderer behavior. A ParticleSystem on a Screen Space - Camera canvas took less main-thread time; use the adapter for masks or sorting between elements ([measured](../coding/ugui-effects.md#particles-between-ui-elements)). Check its current license/version before adoption; do not add it silently.

Convert world pickup to screen using the correct world camera, then into target RectTransform local coordinates with `RectTransformUtility.ScreenPointToLocalPointInRectangle`; Overlay uses null UI camera, camera canvases use their event/render camera. Keep endpoints/control points in one common coordinate space. Handle resolution/layout/safe-area changes and destroyed targets.

Suggested timeline: 0–0.15 s radial burst 20–50 logical pixels; stagger starts 0–0.15 s; travel 0.45–0.7 s along quadratic Bezier `p=(1-t)^2*p0+2*(1-t)*t*c+t^2*p1`, eased toward counter; shrink slightly near arrival. One small target pulse on clustered completion, not a flash per coin every frame.

Gameplay credits the actual reward once. Decorative coin count need not equal currency amount; cancellation, skip and target destruction must still finish/release each pooled visual once. Cache arrays/references; no per-frame LINQ/material instantiation. Minimal/low: 3–5 Images; high: richer art/trails with explicit Canvas rebuild budget. Masking/sorting problems → debug Canvas hierarchy/camera before particle sort mode. [Lifecycle](../particle-authoring/lifecycle.md), [quality](../particle-authoring/quality.md).

## Pooled Images or one graphic

| Icons in the air | Use |
| --- | --- |
| up to 50 | pooled `Image` objects, moved by one loop |
| more, or several bursts at once | one graphic that draws them all, below |

Main thread per frame above an empty canvas (IL2CPP / CoreCLR): 10 icons 0.028 / 0.024 ms in one graphic against 0.042 / 0.047 ms as pooled Images; 50 icons 0.033 / 0.028 against 0.051 / 0.069; 200 icons 0.098 / 0.060 against 0.27 / 0.28. An object with a coroutine per icon, made and destroyed each time, took 0.35 / 0.38 ms at 200 and left 1,899 bytes of garbage per icon (CoreCLR).

## One MaskableGraphic for all icons

Every icon is a struct in an array and a quad in one mesh. There is no object per icon, so nothing to pool, and one draw call.

```csharp
using System;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

/// Icons that fly from a point to a counter, all in one mesh.
/// Stretch it over the canvas, on a child canvas of its own that lies above the rest.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class FlyingIcons : MaskableGraphic
{
    private struct Icon { public Vector2 From, Push; public float Age, Speed; public int Amount; }   // Age 0 to 1, below 0 still waiting

    [SerializeField] private Sprite _sprite;
    [SerializeField] private RectTransform _target;
    [SerializeField] private float _size = 48f, _shortest = 0.5f, _longest = 0.75f;
    private Icon[] _icons = new Icon[32];
    private Vector2 _goal;
    private int _count;

    /// At most once per frame, with the sum of all icons that landed in it.
    public event Action<int> Arrived;

    public override Texture mainTexture => _sprite != null ? _sprite.texture : base.mainTexture;

    /// from: a position on the canvas like Transform.position of a button. The amount is only for the counter on the screen; book the reward before.
    public void Launch(Vector3 from, int icons, int amount)
    {
        enabled = true;
        if (icons < 1 || !isActiveAndEnabled) { Arrived?.Invoke(amount); return; }   // nobody would see them fly
        if (_count + icons > _icons.Length) Array.Resize(ref _icons, Mathf.Max(_count + icons, _icons.Length * 2));
        Vector2 start = rectTransform.InverseTransformPoint(from);
        for (int i = 0; i < icons; i++)
        {
            float speed = 1f / UnityEngine.Random.Range(_shortest, _longest);
            _icons[_count++] = new Icon
            {
                From = start,
                Push = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(40f, 120f),
                Age = -UnityEngine.Random.Range(0f, 0.15f) * speed,
                Speed = speed,
                Amount = (int)((long)amount * (i + 1) / icons - (long)amount * i / icons),   // adds up to amount exactly
            };
        }
    }

    protected override void Awake()
    {
        base.Awake();
        raycastTarget = false;   // it covers the whole screen
    }

    private void Update()
    {
        float seconds = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        if (_target != null) _goal = rectTransform.InverseTransformPoint(_target.position);
        int kept = 0, landed = 0, before = _count;
        for (int i = 0; i < before; i++)
        {
            Icon icon = _icons[i];
            icon.Age += seconds * icon.Speed;
            if (icon.Age < 1f) _icons[kept++] = icon; else landed += icon.Amount;
        }
        _count = kept;
        SetVerticesDirty();
        if (kept == 0) enabled = false;   // nothing in the air: no mesh, no Update
        if (kept < before) Arrived?.Invoke(landed);
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Vector4 uv = _sprite != null ? DataUtility.GetOuterUV(_sprite) : new Vector4(0f, 0f, 1f, 1f);
        float aspect = _sprite != null ? _sprite.rect.width / _sprite.rect.height : 1f;
        Color32 tint = color;
        for (int i = 0; i < _count; i++)
        {
            Icon icon = _icons[i];
            float t = icon.Age, rest = 1f - t;
            if (t < 0f) continue;
            // thrown out from the start and pulled to the goal: at t = 1 exactly there, even if the goal moves
            Vector2 at = Vector2.LerpUnclamped(icon.From + icon.Push * (1f - rest * rest * rest), _goal, t * t * t);
            float half = _size * 0.5f * (1f - 0.3f * t), side = half * aspect;
            int first = mesh.currentVertCount;
            mesh.AddVert(new Vector3(at.x - side, at.y - half), tint, new Vector4(uv.x, uv.y));
            mesh.AddVert(new Vector3(at.x - side, at.y + half), tint, new Vector4(uv.x, uv.w));
            mesh.AddVert(new Vector3(at.x + side, at.y + half), tint, new Vector4(uv.z, uv.w));
            mesh.AddVert(new Vector3(at.x + side, at.y - half), tint, new Vector4(uv.z, uv.y));
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first + 2, first + 3, first);
        }
    }

    // Closed or skipped in mid flight: the counter still gets the rest
    protected override void OnDisable()
    {
        base.OnDisable();
        int rest = 0;
        for (int i = 0; i < _count; i++) rest += _icons[i].Amount;
        bool any = _count > 0;
        _count = 0;
        if (any) Arrived?.Invoke(rest);
    }
}
```

## Launch the icons, count up, end cleanly

```csharp
_coins.Arrived += amount => { _shown += amount; _label.SetText("{0}", _shown); _pulse.Play(); };   // once, in Awake

_wallet.Add(reward);                                   // the real booking, now
_coins.Launch(_chestButton.position, 12, reward);      // only the picture of it
```

- **The reward is booked before the start**, the icons only move the number on the screen. `Arrived` reports the whole amount exactly, also with 7 icons for 100 coins, and also when the screen is closed in mid flight: `OnDisable` reports the rest.
- **One callback per frame** with the sum: one label update, one pulse and one sound, however many icons land together.
- **The path ends on the target even if the target moves**: `lerp(free path, target, t * t * t)` is exactly the target at t = 1. A target that is destroyed keeps its last place.
- **Nothing in the air: the component is off.** An empty graphic that still marks itself dirty each frame keeps its canvas rebuilding.
- **A child canvas of its own** for the component, above lists and masks. It changes every frame, and only its canvas is rebuilt. Stretch it over the whole flight.
- **Start from an object in the 3D world**: `RectTransformUtility.ScreenPointToWorldPointInRectangle` with the RectTransform of the component, the screen point from the world camera, and the canvas camera (`null` for Screen Space - Overlay). Pass the result as `from`.
- **One texture per component.** A sprite from an atlas works if the atlas has Allow Rotation and Tight Packing off, like every UI atlas. Two kinds of icon: two components.
- **`RectMask2D` above it** hides the whole graphic as soon as its own rectangle leaves the mask, not when the icons do.
- **A handler that starts the next wave** first checks that its own view is still active. When the screen closes, `Arrived` comes from `OnDisable`, `Launch` answers at once with `Arrived`, and the two would call each other without end.
- Fewer than 16,250 icons in the air: a canvas mesh of 65,000 vertices or more throws.

Sources: [ParticleEffectForUGUI](https://github.com/mob-sakai/ParticleEffectForUGUI), [screen conversion](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/RectTransformUtility.ScreenPointToLocalPointInRectangle.html).
