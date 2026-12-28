# Numbers: upright sprites

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. 6000.7.1f1, URP 17.7, Windows x64 release players (IL2CPP Master / CoreCLR), i7-5930K, GTX 1080 Ti, 1280 x 720.

## Area of the shadow

Rule: [the fix](../knowledge/shader-recipes/upright-sprites.md#why-the-shadow-of-a-card-vanishes-and-the-fix). Sun 40 degrees high from 8 directions, seen from above. Expected: area of the picture / tan(40 degrees).

| Card | Share of the expected area |
| --- | --- |
| turned in the shadow pass, 8 directions | within 0.046 of 1 |
| as it stands, light from 0 / 30 / 60 / 85 degrees to the side | 0.97, 0.83, 0.48, 0.054 |

## 500 characters, a new picture every frame

Rule: [picture of the sheet](../knowledge/shader-recipes/upright-sprites.md#picture-of-the-sheet-without-an-own-material-or-mesh). Sheet with 8 pictures, one sun with shadows, median of 5 runs.

| Way | Set the pictures | Main thread | Frame |
| --- | --- | --- | --- |
| nothing changes | | 0.71 / 0.55 ms | 0.77 / 0.70 ms |
| `SetShaderUserValue` | 0.020 / 0.021 ms | 0.91 / 0.58 ms | 0.98 / 0.73 ms |
| own mesh, `mesh.uv` | 0.33 / 0.17 ms | 1.7 / 1.0 ms | 2.2 / 1.5 ms |
| SpriteRenderer, `sprite` | 0.033 / 0.036 ms | 0.81 / 0.68 ms | 0.87 / 0.72 ms |
