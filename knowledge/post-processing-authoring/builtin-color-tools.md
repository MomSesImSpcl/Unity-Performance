# Choose built-in grading tools by the change required

Unity 6.7 / URP 17.7. Enable only the intended parameter overrides. Tune under the chosen [tone/output transform](tone-exposure.md); effects baked into the grading stage do not execute in the Inspector's list order.

| Override | Practical operation and controls |
| --- | --- |
| White Balance | Temperature warms/cools; Tint compensates green/magenta. Neutralize a reference first; sliders are not direct Kelvin values |
| Color Adjustments | Post Exposure (EV), Contrast, Color Filter (multiplication), Hue Shift and Saturation. Post Exposure is grading-stage brightness, not automatically physical camera exposure |
| Channel Mixer | Each output R/G/B is a weighted sum of input channels. Identity is each channel's own 100%, others 0%. Useful for controlled monochrome/false color; check neutrals and negative/extreme mixes |
| Lift Gamma Gain | Broad three-way shadow/midtone/highlight treatment. Trackball hue plus lightness offset; Gamma uses a power-related response. Not three disjoint hard bands |
| Shadows Midtones Highlights | Color/lightness by tonal region with explicit Shadow/Highlight Start/End limits and contribution graph. Keep limits ordered and transitions smooth |
| Split Toning | Shadows/Highlights hue/saturation and Balance; adjusting color Value also changes brightness. Use modest saturation to retain material color |
| Color Curves | Master/R/G/B response; Hue vs Hue, Hue vs Sat, Sat vs Sat, Lum vs Sat. Useful for narrow palette adjustments; abrupt curves cause banding/discontinuities |
| Color Lookup | Authored 2D lookup texture plus Contribution; [size/encoding/transition contract](lut-authoring.md) |

**Artistic starts:** neutral controls first; Temperature ±10, Contrast +10, Saturation -5 or a small shadow/highlight hue bias are exploration values. Do not turn on all these operations just because a profile supports them. A saturated Color Filter can erase hue distinctions; Channel Mixer can change luminance even when the picture looks monochrome.

**Reconstructible custom equivalents:** matrix channel mix `out=mul(M,in)` with a declared row/column convention; scalar ramp/curve sampling; `lerp(gray,color,saturation)` in the stated working space. HSV/hue changes are artistic transforms and not radiometric light blending. [Color math](color-math.md). Unity's exact grading sequence/color spaces should use its supported overrides instead of an approximate reordered clone.

Runtime cache the actual component and call Override when enabling a parameter; use scene/runtime profiles and [ownership rules](runtime-volumes.md). Combine environmental numeric grades through Volume priority/weight, not by repeatedly modifying a shared asset. Texture/enum transitions are discrete.

Verify gray/color ramps, skin/palette identity, dark gradients, emissive saturation and regional transitions. Washed-out or clipped output needs domain/exposure investigation before stronger contrast. [Existing grading/banding authority](../post-processing/color-grading-tonemapping.md).

Sources: [6.7 effect list](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list), installed override fields and LutBuilderHdr/Ldr.
