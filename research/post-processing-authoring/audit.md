# Post-processing authoring audit

Fresh-main base **f5ff0e4**, version **2.17.14**, includes optimization research from #106. Baseline `node scripts/validate-skills.cjs`: **453 topics, 1378 preserved lines, 10 dropped navigation lines, errors []**. Local checkout/remote verified. Created only `knowledge/post-processing-authoring` from freshly fetched main; original shader checkout was clean.

| Existing source | Reuse / gap |
| --- | --- |
| authoring/post-processing-grading | Volume/LUT/AO/flares setup overview; needs artistic usage, full built-in control guidance, transitions and overlap lifecycle |
| authoring/cameras-stacking-capture | Camera/overlay/capture configuration; needs effect ownership/UI exclusion recipes |
| post-processing (20 topics) | Authoritative 6.7 pipeline/algorithms/cost/source findings; link them instead of writing another performance library |
| authoring/shaders-urp-features | Existing renderer/Graph skeleton; use it for integration and add a compact tested Volume-controlled example where helpful |
| shaders and lighting/2d/ui | Reuse coordinates, sampling, correctness, scene lighting, atlas/camera and UI filter constraints |
| knowledge/shader-authoring branch cb518d0 | 89 pending shader creation topics; audited read-only in prior task. Not on fresh main, so do not create broken local dependencies or silently import that branch |
| knowledge/particle-authoring branch be3d891 | Pending particle work; no dependency import. Explain when particles/geometry are required and link existing main VFX knowledge |

No subagents are authorized by applicable AGENTS/skill instructions. Earlier research files describing their own agent workflows are historical evidence, not current instructions. The task is authoring knowledge; no new comparative GPU benchmark campaign is needed. Native checks will cover finite functionality/visual mechanisms on this Windows PC, with mobile/XR limits explicit.

Proposed version **2.20.0** avoids pending particle 2.18.0 and shader 2.19.0. Recheck remote before publication. Plan two optional flat categories, post-processing-authoring and post-processing-recipes; group related effects/styles, reuse mathematical blocks and avoid one file per visual variation.
