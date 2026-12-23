# Shields, force fields, holograms and glitches

ID: fx.shield. Family: science fiction/magic. Keywords: barrier, shield impact, protective dome, hologram, digital glitch. [Conventions](reading-recipes.md); suggested 2 m sphere/hemisphere, camera 4–10 m. Assets: low-poly shell mesh, rim/grid/scan shader, hit ring/star.

Use mesh shader for continuous barrier, particles for contact. Shell: alpha/Fresnel rim with restrained grid/noise, pulse strength and optional depth intersection. Fresnel depends on view/normal, not shield health; use a separate gameplay parameter for health/charge. Check front/back faces and winding. URP/HDRP/Built-in need their own compatible shader implementation.

Impact: gameplay provides point/normal. Convert hit into shell local space, animate a distance-based ripple or spawn one oriented ring over 0.2–0.4 s. Add 4–8 sparks, life 0.15–0.35 s, bright element color → dark hue, Fade alpha. Multiple hits need bounded state slots/rings; do not overwrite one shared material for all shield instances.

Hologram: mesh/sprite alpha with scrolling scan bands, Fresnel edge and controlled opacity interruptions; add sparse digital blocks. Glitches use short discrete offsets/bands, not continuous high-amplitude camera distortion. Differentiate digital disintegration from a physical explosion. [Erosion/distortion](../particle-techniques/erosion-distortion.md), [disintegration](disintegration.md).

Loop barrier while gameplay says active; fade shell, stop motes, drain contacts on deactivate. Reset hit slots, palette and material parameters before pooling. Minimal/low: simple rim shell and hit sprite; high: supported depth/refraction and selected lighting. Sorting artifacts at overlapping shells → reduce layers and inspect render order; glowing opaque ball → reduce coverage/alpha, preserve negative space. [Materials](../particle-authoring/materials.md), [quality](../particle-authoring/quality.md).

Sources: [shader math](https://thebookofshaders.com/07/), [mesh/Fresnel breakdown](https://danielilett.com/2022-03-05-tut5-23-botw-bomb/).
