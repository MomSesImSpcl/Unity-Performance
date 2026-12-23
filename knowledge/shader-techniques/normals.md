# Normal detail, reconstruction and deformation

Unity 6.7. A normal must be a direction in a declared basis. Transform normals with the appropriate inverse-transpose path under non-uniform scale; directions transformed like positions give wrong lighting. [Coordinates](../shader-authoring/coordinates.md).

**Texture normals:** import as Normal Map; Graph Sample Texture 2D Type Normal outputs decoded values. Feed tangent-space normal into a tangent-space Normal block, or Transform Tangent→World before a world-space block. HLSL uses the package's unpack helper (including platform packing), then a tangent basis with mesh tangent sign and odd-negative-scale handling. Normalize after interpolation/transformation. Do not decode twice or treat encoded RGB as a color.

**Height normals:** for a plane parameterized by x/y and height h, use slopes `dx=(h(p+sx)-h(p-sx))/(2*sx)` and equivalent dy, then `normalize(float3(-dx,-dy,1))`. Units and texture-axis orientation matter. Graph Normal From Height uses screen derivatives; Normal From Texture samples height. Neither creates geometric silhouette. Normal intensity is not a universal texel-independent height scale.

**Blend:** use Graph Normal Blend with its chosen mode, or a tested reoriented-normal blend. Lerp decoded normals then normalize is a controllable approximation; it flattens/opposes detail differently from reorientation. Never blend encoded RGB with ordinary layer weights and assume the result is a unit vector. [Triplanar](mapping.md) requires all projections in a common reoriented basis.

**Displacement:** changing position changes the geometric normal. For analytic height y=f(x,z), normal is proportional to `(-df/dx,1,-df/dz)`. For general deformation, transform tangent directions by the deformation Jacobian or reconstruct from deformed neighbors and cross them in the declared orientation. Fragment DDX/DDY position can supply a flat geometric normal, with face orientation handled explicitly; it is not interpolated smooth shading.

**Two-sided surfaces:** decide whether backfaces flip normal/tangent according to the selected target's double-sided mode. Hair, leaves, cloth and glass need deliberate backface behavior. A negative object scale can invert handedness; verify it with a directional normal test.

Test a neutral sphere/plane with a moving light; rotate the object 90 degrees, mirror it, scale axes differently and compare tangent debug colors. Inverted dents suggest a channel/UV-axis mismatch; seams suggest tangent basis/import or atlas padding; dark surfaces can come from unnormalized/opposing normals. [Existing correctness rules](../shaders/shader-correctness.md).

Sources: [Normal From Height](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Normal-From-Height-Node.html), [Normal Blend](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Normal-Blend-Node.html).
