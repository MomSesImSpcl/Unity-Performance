# Light bounds, attenuation, layers and cookies

Unity 6.7 / URP 17.7. Apply when local-light pixel evaluation or texture bandwidth dominates after [assignment](light-assignment.md) is controlled.

Punctual diffuse/specular evaluation combines geometric direction, distance/cone attenuation, material BRDF, shadow visibility and optional cookie. A physically motivated inverse-square term is `1/max(distanceSquared,epsilon)` with a smooth finite-range window; the exact URP mode/coefficients come from RealtimeLights.hlsl and light data. Reuse its squared-distance arithmetic and supplied coefficients; don't replace attenuation with `1/d` or remove the smooth window solely to save an instruction. Visible brightness, HDR energy and range transitions change.

A tighter range/spot cone reduces both assignment coverage and the receiver loop's useful region. A tiny range combined with extreme intensity may still create a sharp edge; preserve the intended falloff. Reject genuinely irrelevant lights before expensive BRDF/cookie/shadow work in a custom loop, but measure branch coherence: a per-lane early exit doesn't necessarily retire fewer wave instructions. Normalize light/view vectors only as required; hoist values invariant across lights or vertices without moving a per-pixel dependency incorrectly.

Cookies add texture reads and atlas/format/residency costs to an existing light; they avoid rendering static blocker shadows only where a projected pattern is adequate. A point cookie needs directional/cubemap handling; a spot uses projected coordinates. Inspect cookie atlas pressure and imports; repeated unique high-resolution animated cookies can erase savings. Cookie identity and source transform must remain coherent during pooled-light reassignment.

Rendering Layers filter which receivers accept a light. They do not automatically eliminate the light from CPU clustering or remove its atlas/shadow geometry work. Shadow-layer controls and GameObject camera culling masks are separate. Deferred layer storage can add bandwidth; wider layer masks can add channels where the implementation requests them. Reduce unnecessary layer complexity but preserve authored receiver/caster relationships.

Per-vertex lighting replaces pixel loops with interpolated diffuse information in supported Forward paths; it misses narrow lights/highlights and fine normal response. Large triangles can interpolate through unlit regions. Clustered paths ignore the per-vertex setting, and transparent particles need their actual lighting/shadow shader variants inspected.

Verify luminance/falloff, cone edges, cookie minification, material roughness, layer exclusions and particle coverage. Measure receiver shading, cookie uploads/residency and shadow passes separately. No instruction-only or texture-only estimate establishes a frame-time win.

Sources: installed RealtimeLights.hlsl / ForwardLights.cs, [source record](../../research/lighting-shadow-performance/source-code.json), [Unity optimization](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization).
