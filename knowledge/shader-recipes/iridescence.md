# SRA-09: Iridescent, pearl and film finishes

Follow [conventions](conventions.md). Use a supported physical film model or a labeled artistic spectrum. Applicable to collectibles, creatures, sci-fi surfaces, automotive finishes and everyday soap/oil materials.

**Controls/assets:** `_Spectrum` repeating color ramp, `_AngleScale` Float >=0, `_Phase` [0,1), `_Variation` >=0, `_FilmMask` linear R and `_Strength` [0,1]. Artistic starts: angle scale 2, strength 0.35. Physical model controls instead expose documented film thickness/IOR units; do not reuse artistic phase as nanometers.

**Graph artistic flow:** Normal and View Direction in one space → Dot → Saturate → One Minus → Multiply AngleScale; add mask/noise × Variation and Phase → Fraction → Sample ramp at (t,0.5). Lerp body/reflective tint with spectrum by FilmMask × Strength; choose Lit reflected color versus unlit emission deliberately. [Thin-film math and limits](../shader-techniques/thin-film.md).

**HLSL:** `t=frac((1-saturate(dot(N,V)))*angleScale+variation*field+phase)`; sample ramp and combine through the declared material model. Physical interference requires optical path, Fresnel/interface terms and spectral-to-RGB approximation; use the supported target implementation when required. An added cosine rainbow is not equivalent.

**Variations:** pearl adds a soft colored sheen over dielectric body; anodized metal retains conductor substrate/oxide; soap bubble combines thin transparent film and changing thickness; oil slick uses a surface film mask over water; beetle/shell uses spatial normals/thickness. Card foil adds directional tangent-space streaks and protected text, [documented separately](card-foil.md).

Low route: authored angle ramp; richer: target-supported physical iridescence/thickness and normal detail. Runtime may animate phase for fantasy art or thickness for a draining film; ordinary solid pearl need not pulse. Reflections, transparent depth and coat modes follow their host target, not a new special render queue by default.

Verify camera and object rotations independently, neutral lighting, front/grazing angles, masks and display processing. If the spectrum is static under angle changes inspect normal/view spaces; if it overwhelms form reduce strength or restore the substrate lighting. Bright HDR emission can wash out colors under tonemapping. [Existing material verification](../shaders/shader-verification.md).

Sources: [Filament models](https://google.github.io/filament/main/materials.html), [Cyanilux foil](https://www.cyanilux.com/tutorials/holofoil-card-shader-breakdown/).
