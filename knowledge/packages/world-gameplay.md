## World and gameplay

Open when building level geometry, navigation, input, UI, AI or localization.

- [`com.unity.probuilder`](https://docs.unity3d.com/Packages/com.unity.probuilder@6.1/manual/index.html): Create, edit and texture custom 3D geometry; also level prototyping and collision meshes.
- [`com.unity.splines`](https://docs.unity3d.com/Packages/com.unity.splines@2.9/manual/index.html): Editor tools, framework and standard data format for working with splines (curves and paths).
- [`com.unity.terrain-tools`](https://docs.unity3d.com/Packages/com.unity.terrain-tools@5.3/manual/index.html): Advanced Terrain features such as erosion, sculpting and Brush Mask Filters.
- [`com.unity.ai.navigation`](https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/index.html): Navigation meshes generated from Scene geometry so characters can move through the world.
- [`com.unity.charactercontroller`](https://docs.unity3d.com/Packages/com.unity.charactercontroller@6.7/manual/index.html): Tools for building character controllers (walking, jumping, collision) on Unity ECS.
- [`com.unity.inputsystem`](https://docs.unity3d.com/Packages/com.unity.inputsystem@6.7/manual/index.html): Player input from devices, touch and gestures; the docs say use it for new projects, not the Input Manager.
- [`com.unity.ugui`](https://docs.unity3d.com/Packages/com.unity.ugui@2.7/manual/index.html): GameObject-based UI (Components, Game view) for game and app interfaces; not for Editor UI.
- [`com.unity.localization`](https://docs.unity3d.com/Packages/com.unity.localization@2.0/manual/index.html): Extends the built-in localization (Unity 6.7): CSV/XLIFF import and export, Google Sheets sync, Addressables loading, pseudo-localization, an upgrade wizard to the built-in system.
- [`com.unity.behavior`](https://docs.unity3d.com/Packages/com.unity.behavior@1.0/manual/index.html): Free visual tool for building behaviors for NPCs, gameplay logic and scene interactions. A 31-node tree costs about 0.3 µs per agent and tick while a leaf runs and 7-12 µs when the whole tree is evaluated, 0 B; setting up an agent takes 0.1-0.4 ms and 10-13 KB (6000.7.1f1 IL2CPP and CoreCLR players). Each agent clones the graph: pool agents. Choice, traps and the hand-written form: [AI behavior](../coding/ai-behavior.md).
- [`com.unity.visualscripting`](https://docs.unity3d.com/Packages/com.unity.visualscripting@1.9/manual/index.html): Node-based visual graphs for game logic instead of hand-written C#, plus an API for programmers.
- [`com.unity.ai.inference`](https://docs.unity3d.com/Packages/com.unity.ai.inference@2.6/manual/index.html): Runs trained neural network models in real time on the CPU or GPU (display name: Sentis).
- [`com.unity.ml-agents`](https://docs.unity3d.com/Packages/com.unity.ml-agents@4.2/manual/index.html): Turns scenes into training environments for ML agents and embeds the trained models; training itself runs in the companion Python package.
