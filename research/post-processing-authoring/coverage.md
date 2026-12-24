# What was checked, and what was not

Unity 6000.7.1f1, URP 17.7. **Unfinished: no look or effect of these pages has been rendered or looked at yet.**

Checked so far:
- The code of all look blocks, `templates/PostLook.cs`, `PostEffectFeature.cs` and `PostEffectVolume.cs` compiles.
- Facts about URP were read in the installed 17.7 source.

Not true yet, until the render run is done and its pictures are looked at:
- "rendered on one test courtyard" at the end of the seven `style-*` pages,
- "tested in 3D, in 2D and with a stacked UI camera" in `renderer-volume.md`. The test scene has no 2D case at all,
- that the shader blocks of the effect recipes compile in Unity.
