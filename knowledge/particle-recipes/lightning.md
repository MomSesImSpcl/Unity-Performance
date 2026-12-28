# Lightning between moving targets and chain lightning

ID: fx.lightning. Family: electricity. Keywords: electrical arc, Tesla, static, bolt, chain lightning. [Conventions](reading-recipes.md); suggested 3 m segment, camera 5–10 m. Assets: narrow white core/colored halo line material, spark/star. Prefer Line Renderer/procedural ribbon + Shuriken endpoints; VFX strips for many GPU branches.

Build a polyline from endpoints A/B with bounded perpendicular offsets, tapering offset to zero at endpoints. Derived route: `lerp(A,B,t) + envelope(t)*(right*noiseX+up*noiseY)`, envelope e.g. `sin(pi*t)`. Build a stable orthonormal basis; handle coincident endpoints and near-parallel reference axes without NaN. Suggested 8–16 segments for a 3 m blockout, then judge screen-space corners.

Core is thin and bright, halo wider and lower alpha; optional 1–3 short branches do not all reach the target. Refresh random shape at an authored cadence (e.g. 12–20 Hz suggestion), move endpoints every rendered frame, interpolate/crossfade shape changes if needed. Fresh unbounded randomness every frame looks like noisy string.

Endpoint sparks: burst 3–6, life 0.08–0.2 s, small outward Cone, white → blue/cyan, Flash alpha. Contact ring on target supplies grounding. Chain lightning reuses one segment per gameplay-selected pair; cap branch decoration independently. Gameplay owns target list, damage and line-of-sight; decorative jitter does not change hit tests.

Pool/cache position arrays, lines and materials; clear on disable, handle destroyed endpoints, stop audio once. Minimal/low: one line + endpoint flash; high: selected branches, noise shader, supported distortion. Invisible on bright background → retain colored/alpha edge. Gap at target → inspect endpoint conversion and frame timing. [Trails](../particle-techniques/trails-ribbons.md), [quality](../particle-authoring/quality.md).

## Bolt or electric arc with a LineRenderer: midpoint displacement in one array

Halve the line, push the middle aside, and repeat with 0.7 times the push for every finer level. The bends of all sizes come from one loop, the ends stay exactly at 0, and nothing is allocated.

```csharp
using UnityEngine;

/// Bolt between two points that may move. The shape is kept relative to them: it changes 15 times a second, the ends follow every frame.
[RequireComponent(typeof(LineRenderer))]
public sealed class LightningLine : MonoBehaviour
{
    private const int Pieces = 32;   // a power of two
    private static readonly Vector3[] Points = new Vector3[Pieces + 1];   // SetPositions copies it, so all bolts share one

    [SerializeField] private float _bend = 0.08f;   // first push to the side, as a share of the length
    [SerializeField] private float _shapesPerSecond = 15f;
    private readonly Vector2[] _shape = new Vector2[Pieces + 1];
    private LineRenderer _line;
    private float _nextShape;

    public Vector3 From { get; set; }
    public Vector3 To { get; set; }

    /// Where the drawn bolt is, 0 to 1 of its length: the start of a branch.
    public Vector3 PointAt(float share) => _line.GetPosition(Mathf.RoundToInt(share * Pieces));

    private void Awake()
    {
        _line = GetComponent<LineRenderer>();
        _line.useWorldSpace = true;
        _line.positionCount = Pieces + 1;
    }

    private void OnDisable() => _line.enabled = false;

    private void LateUpdate()
    {
        Vector3 way = To - From;
        float length = way.magnitude;
        _line.enabled = length > 0.01f;
        if (length <= 0.01f) return;
        if (Time.time >= _nextShape)
        {
            _nextShape = Time.time + 1f / _shapesPerSecond;
            NewShape();
        }
        Vector3 right = Vector3.Cross(way, Mathf.Abs(way.y) < 0.9f * length ? Vector3.up : Vector3.right).normalized * length;
        Vector3 up = Vector3.Cross(way, right) / length;
        for (int i = 0; i < Points.Length; i++) Points[i] = From + way * (i / (float)Pieces) + right * _shape[i].x + up * _shape[i].y;
        _line.SetPositions(Points);
    }

    // Halve every piece and push its middle aside, 0.7 times as far on each finer level. Both ends stay 0.
    private void NewShape()
    {
        float push = _bend;
        for (int step = Pieces; step > 1; step /= 2, push *= 0.7f)
            for (int i = step / 2; i < Pieces; i += step)
                _shape[i] = (_shape[i - step / 2] + _shape[i + step / 2]) * 0.5f + Random.insideUnitCircle * push;
    }
}
```

- **Shape and ends are separate.** The shape changes 15 times a second, the ends follow their targets every frame. A bolt that reads its ends only for a new shape hangs behind a moving target.
- **0.7 makes it jagged.** With 0.5 the small bends vanish and the bolt looks like a worm, with 0.9 like a brush.
- The bolt bends aside by at most 2.8 times `_bend` of its length, 0.22 at 0.08.
- Core and halo come from one line: 0.25 m wide, `sharedMaterial`, core in the inner 10 % of the width, halo over the rest ([look](../shader-recipes/beams-cosmic.md)). `LineRenderer.material` makes a copy per bolt that you must destroy.
- **Branch**: a second `LightningLine` with half the width. Set its `From` every frame to `bolt.PointAt(share)`, with a share between 0.25 and 0.75 (at worst it hangs one frame behind, which nobody sees in a bolt that jumps), `To` lies 20 to 40 degrees aside, a third of the length away.

## Line or shader for many bolts

| ms per frame, IL2CPP / CoreCLR | Main thread, 20 bolts | 200 bolts | GPU, 20 bolts | 200 bolts | Good for |
| --- | --- | --- | --- | --- | --- |
| `LightningLine`, 33 points | 0.13 | 0.37 / 0.45 | 0.0061 | 0.044 / 0.043 | paths that bend, branches, long bolts close to the camera |
| line with 2 points, [`BoltY` in the pixel shader](../shader-recipes/beams-cosmic.md) | 0.12 | 0.23 / 0.26 | 0.0092 | 0.050 / 0.044 | many straight bolts that are small on the screen |

The shader bolt needs a line as wide as its bends, about 0.4 of its length, and computes the noise for every pixel of it. (3 m bolts, 1280x720.)

Sources: [Line Renderer](https://docs.unity3d.com/6000.7/Documentation/Manual/class-LineRenderer.html), [Trails](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysTrailsModule.html).
