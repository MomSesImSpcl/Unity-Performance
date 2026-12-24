# Pinned code studies and licensing scope

Exact commits, selected paths, hashes and retrieval status: [sources.json](sources.json). No external shader/engine source, binary, art or package cache is distributed in this expansion. Original validation fixtures are separate. A repository's license doesn't automatically cover its submodules/assets/dependencies.

| Repository / pin | Selected study | Consequence |
| --- | --- | --- |
| TheRealMJP/Shadows `a83ce99377c7b46f2faecfbd7769726004f4db81` | MSM Cholesky/bias conditioning, disc kernel definitions, Mesh receiver-plane Jacobian/EVSM reads; MIT notice | Prefiltered methods need reconstruction/precision, derivative bias needs degenerate handling; not a copied Unity shader |
| WickedEngine `810308b42b433ff5f7525ddf731dcbb179caafc8` | shadowHF PCF/optional PCSS, float comparison, atlas clamp; screen-depth stepping/light-list wave loop; MIT notice | Atlas borders, precision and sequence/list structure matter; author's hardware comments aren't a Unity speed claim |
| Filament `e617d5e7de692885c60b940c521f4a9c4eb25e39` | Froxelizer buffer capacity and JobSystem integration, selected public IBL/SH/occlusion text; Apache-2.0 notice | CPU/GPU assignment designs differ; capacity and bandwidth need explicit bounds. Selected shadowing.fs path was unavailable, not inspected |
| RTXDI `fdbd9b36dc55827b67a03f926e78cfad9b1c1c57` | README and ReSTIRDI pass orchestration (candidate, temporal, spatial, shading); NVIDIA license text | Integration/history/visibility/denoise are separate work. SDK submodules/algorithms aren't claimed fully audited |
| RTXGI-DDGI `f33e496ca31b3f0eec1c4e2cbaa8bb620e337fa6` | DDGIVolume resource ownership/relocation/classification; ProbeBlending hysteresis/large-change/backface logic; NVIDIA license text | Probe updates include more than tracing rays; no SDK port/performance result |
| XeGTAO `a5b1686c7ea37788eeb3576b5be47f7c03db532c` | README pipeline, depth prefilter and edge-aware denoise structure; MIT notice | AO is not full GI; reuse existing Unity AO/SSR topics instead of cloning an AO library |

Unity Graphics staging observed at `6de268e9fa9bf600de3ffa992d780c231f32915e`. The installed release is authoritative for local checks. Downloaded ForwardLights, additional shadow pass/atlas, Shadows.hlsl and RealtimeLights matched installed raw hashes at retrieval; MainLightShadowCasterPass differed. No release Git commit was invented from a package content-cache suffix. See [source-code.json](source-code.json) for installed file hashes.

All studies are read-only and scoped to the listed files/sections. No whole-repository review, native port, engine benchmark reproduction or complete correctness proof is claimed.
