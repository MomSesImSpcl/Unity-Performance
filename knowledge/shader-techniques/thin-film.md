# Thin film, pearlescence and artistic spectra

Unity 6.7. Distinguish a rainbow lookup from a physical thin-film interface. Both can look iridescent; only a model with wavelength, thickness, indices and interface phase/Fresnel terms approximates interference physics.

**Artistic Graph:** Normal and View Direction in one space → Dot Product → Saturate → One Minus → Multiply `_AngleScale`; add a linear thickness/noise texture × `_ThicknessVariation` and bounded phase → Fraction → sample a repeating color ramp. Mask/scale this into surface color or reflected/emissive tint according to art direction. No physical nanometer interpretation is implied.

**HLSL equivalent:** `t=frac((1-saturate(dot(N,V)))*angleScale+variation*mask+phase)`; sample spectral artwork at `(t,0.5)`. A cosine palette is another controllable approximation. Tone mapping can desaturate bright spectra; test radiance and base-color modes separately. [Color](color-gradients.md), [Fresnel](fresnel-matcap.md).

**Physical route:** optical path difference includes `2*nFilm*thickness*cos(thetaFilm)` with consistent length/wavelength units; use Snell's law for thetaFilm, interface phase shifts and polarized/multiple-reflection terms where the chosen model requires them. Integrate spectra to the working RGB primaries or use a validated approximation. A cosine of RGB wavelengths alone omits much of that model. Use HDRP's appropriate iridescence material mode/inputs where available rather than adding an unlit rainbow to a physical BRDF.

Anodized metal, oil film, soap bubbles, pearl, beetle shells and card foil have different substrates and microstructure. Pearlescence can mix a broad colored sheen with dielectric body color; metal foil reflects its environment; soap needs thin transparent film. Do not assign metallic=1 to every rainbow effect. [Iridescence recipe](../shader-recipes/iridescence.md).

Controls: artist phase [0,1), angle scale >=0, variation >=0 and mask; physical film thickness uses a clearly labeled unit/range supported by the selected target. A tutorial's thickness slider is not a universal Unity convention. Animate phase for fantasy materials, vary thickness spatially for oil/soap, or keep it static for pearlescent coatings.

Check camera/object rotation independently, front/grazing views, neutral illumination, color-space import, reflection visibility and text exclusions. A fixed rainbow painted into UVs is a valid pattern but not view-dependent iridescence. [Existing material/numerical limits](../shaders/shader-numerics.md).

Sources: [Filament material models](https://google.github.io/filament/main/materials.html), [Cyanilux card study](https://www.cyanilux.com/tutorials/holofoil-card-shader-breakdown/).
