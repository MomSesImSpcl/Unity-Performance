# Shadow atlas allocation and resolution loss

Unity 6.7 / URP 17.7. Use when shadow quality changes as lights appear or atlas warnings occur. Main-light cascades and punctual lights use separate shadow atlases; a point requests six slices, a spot one.

An area estimate is only a lower bound: sum(faceCount × requestedEdge²), plus placement/filter borders. Equal-sized tiles fit a square power-of-two grid; mixed tiers, whole-light grouping and slice limits invalidate a universal `edge = tier × factor` formula. Atlas resolution controls capacity and allocation memory, not just visible softness.

Installed AdditionalLightsShadowAtlasLayout sorts requests by requested resolution descending, then hard before soft, then camera distance and stable light/slice indices. It estimates a scale needed to fit requests; when the least-priority light would fall below the hard/soft minimum, it drops that light's slices. It packs remaining square slots, subdividing unused squares; if packing fails it can scale and retry. The slice count also has a platform-dependent cap. Thus overflow may reduce resolution or remove shadows, rather than shrink every light uniformly forever.

Reduce unnecessary shadow lights/faces first; lower the tiers of lights with little screen-space benefit; choose an atlas that holds the worst simultaneous set with headroom. Keep priorities stable around transitions. Raising every light to High can reduce other lights' effective resolution. Rendering Layers and a light's receiver importance don't automatically establish atlas priority.

Memory estimate for an uncompressed depth atlas: edge² × bytesPerTexel × layers/samples, plus implementation alignment. A 2048² D16 plane is 8 MiB; D32 is 16 MiB. These are arithmetic estimates, not measured allocations or guaranteed URP formats. Doubling each edge quadruples base storage and potential fill; inspect the actual depth format and extent in a capture.

Verify requested tiers versus allocated slice dimensions, omitted lights, face count and warnings while moving the camera. Capture dense views and priority changes; distinguish lower *atlas* resolution from lower *per-light* resolution. Prefer reducing caster work if geometry dominates instead of enlarging the atlas. [Casters](shadow-casters.md), [bias](shadow-bias-precision.md).

Sources: installed AdditionalLightsShadowAtlasLayout.cs / ShadowUtils.cs, [source record](../../research/lighting-shadow-performance/source-code.json), [Unity resolution](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadow-resolution-urp).
