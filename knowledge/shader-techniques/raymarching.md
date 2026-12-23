# Ray marching, sphere tracing and volume integration

Unity 6.7. Declare ray origin/direction, coordinate scale, near/far interval and output depth/coverage. A camera ray, proxy-mesh ray and light ray are different inputs. Orthographic rays have varying origins with parallel directions.

**Sphere tracing:** for normalized ray rd in field units, advance t by a conservative positive distance bound to the surface; stop at epsilon, far bound or maximum steps. A generic noise/implicit field is not automatically a safe bound. Non-uniform scale, displacement and smooth combinations require conservative distance corrections. Starting inside needs an explicit policy; negative steps can move backwards.

**HLSL skeleton:** initialize t at the valid interval start; bounded loop: p=ro+rd*t, d=SceneDistance(p), hit if abs(d)<epsilon, else advance with the proven distance rule; terminate beyond far. Miss returns transparent/background according to the host pass. Estimate normal with central differences at a declared world epsilon, or use analytic gradients. Shadow/AO/reflection rays are extra features, not implied by the primary hit.

**Graph:** put the bounded trace in a Custom Function with explicit ro/rd/limits and hit/color/depth outputs; use a Fullscreen or proxy-mesh target that supplies the right ray and pass behavior. Arbitrary loops are not ordinary node repetition. [SDF composition](sdf-composition.md), [fullscreen integration](../shader-authoring/fullscreen.md).

**Volumes:** intersect a finite proxy bounds; integrate density with step length ds. For extinction sigma>=0 use step transmittance `exp(-sigma*density*ds)`. Accumulate front-to-back radiance weighted by current transmittance and update it multiplicatively. Correct for ds so changing step count does not arbitrarily change opacity. Emission, scattering, lighting and phase functions are separate model choices. Scene depth clips the march interval to avoid drawing through opaque geometry.

If the hit must occlude scene geometry, write the correct API depth and provide matching depth/shadow behavior. An attractive fullscreen picture without depth integration is a background, not a complete scene object. XR, dynamic resolution, camera-relative coordinates and temporal jitter require explicit camera contracts.

Quality starts with a simple bounded sphere/box or baked volume. Raise samples/refinement only after checking silhouettes, thin features and edge misses. A heightfield/mesh, flipbook or cubemap can replace a full volume when it meets the desired appearance. [Existing raymarch cost/correctness](../authoring/shaders-raymarch-noise.md).

Sources: [Inigo Quilez distance functions](https://iquilezles.org/articles/distfunctions/), [existing raymarch guide](../authoring/shaders-raymarch-noise.md).
