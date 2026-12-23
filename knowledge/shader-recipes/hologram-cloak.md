# SRA-23: Holograms, scans, glitches and cloaking

Follow [conventions](conventions.md). Unlit transparent/additive scan display or supported refractive cloak. Declare world/object/screen anchoring, depth/sort state, alpha and scene-color requirements. These are designed visual effects, not true invisibility or volumetric displays.

**Controls:** `_ScanScale` inverse local/world units, `_ScanPhase`, `_ScanWidth` [0,1], `_HoloColor` HDR, `_GlitchStrength` UV/world units, `_Cloak` [0,1] and linear noise/masks. Artistic start: 20 scan bands per host height and strength 0.02 UV; match final pixel scale.

**Graph hologram:** stable Position Y × ScanScale + phase → Fraction → threshold/smooth band; multiply original coverage, combine with rim and flicker envelope → Alpha/color. UV-row ID → stable hash + bounded event-time gate → X displacement before artwork sample for a digital glitch. Move geometry only when a vertex offset is intended; fragment UV jitter cannot move its silhouette.

**HLSL:** `band=1-smoothstep(width-aa,width+aa,frac(y*scale+phase))` with a valid seam/derivative strategy; tint base art and add rim/emission. Avoid newly randomized whole-frame values unless a flicker event is desired. For cloaking, blend normal surface with supported background distortion by Cloak; scene-copy refraction cannot hide offscreen/occluded information or reproduce transparent objects absent from the source. [Refraction limits](../shader-techniques/reflection-refraction.md).

**Wireframe:** barycentric edge masks require per-triangle barycentric data (often duplicated mesh vertices) or another edge source; a UV grid is not actual topology wireframe. Geometry-stage injection is not universally supported. **X-ray/highlight/heat:** render an owned object mask/depth/ID and composite the desired palette; ordinary scene luminance is not actual heat. [Selection integration](outlines-selection.md).

Variations: holographic display keeps text stable with restrained scan; scanning sweep combines a plane distance and silhouette; digital disintegration uses [erosion](dissolve-burning.md); camouflage emphasizes subtle distortion; glitch uses sparse timed row offsets. Low: scan texture/rim; richer: multi-layer geometry, owned scene/mask resources and supported refraction.

Verify stationary/moving host/camera, text readability, slow phases, camera stacking, XR and screen boundaries. Scanlines swimming with object motion indicate wrong anchoring; transparent sorting remains a host issue. [Existing precision rules](../shaders/shader-numerics.md).

Sources: [Book of Shaders patterns](https://thebookofshaders.com/09/), [Scene Color](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Scene-Color-Node.html).
