# Migrating from v5 to v6

v6 removes parts that nothing used or that Unity and .NET have themselves, and adds `RequestGuard`, `RateLimit` and `ModLoader`. If your project compiles after the update, there is nothing to do.

**Fields of a type marked *(saved)* have values in scenes, prefabs or assets.** Do not just delete the field when it no longer compiles: give it a type of your own with the same field names, or for an enum with the same order. Then the values stay.

## Removed types

| Removed | Use instead |
|---|---|
| `BankReference` (FMOD) *(saved)* | A `[BankRef] string` field, and a `bool` if you preload; or a struct of your own with the fields `bank` and `preloadSamples`. |
| `EventReferenceExtensions.PlayOneShot` with parameters (FMOD) | `RuntimeManager.CreateInstance`, `setParameterByName`, `set3DAttributes`, `start`, `release`. The assembly `MomSesImSpcl.Utilities.FMOD` is gone: remove it from your asmdefs, and the define `FMOD` if only this package needed it. |
| `RpcTargetExtensions.NotServerAndSender` (Netcode for GameObjects) | `RpcTarget.Not(ids, RpcTargetUse.Temp)` with `NetworkManager.ServerClientId` and `rpcParams.Receive.SenderClientId` in a `NativeArray<ulong>`; it copies the ids. The assembly `MomSesImSpcl.Utilities.Netcode` is gone: remove it from your asmdefs. |
| `[ChildLabel]` and both drawers | A property drawer for the type, or `[TupleLabels]` for a `SerializedTuple`. With Odin: `[LabelText]` on the field of the type. The saved values stay. |
| `PlatformDetector`, `PlatformDetector.jslib` | `Application.platform`, `Application.isMobilePlatform`, `Application.isConsolePlatform`, `Application.isEditor`. In Web builds `isMobilePlatform` also recognizes phones. |
| `Dimension`, `Direction` *(saved)* | An enum of your own with the same order: `Both, Width, Height`; `Up, Down, Left, Right, Forward, Back`. |
| `ReferenceType<T>` *(saved)* | `System.Runtime.CompilerServices.StrongBox<T>` in code. In a serialized field use the plain value: Unity shares an object only inside one component or asset, and only with `[SerializeReference]`. |
| `LongEnumerator`, `foreach` over a `long` (`LongExtensions`) | `for (long i = 0; i < n; i++)`. `foreach` over an `int` or a `Range` stays. |
| `CombinedBindingFlags`, `EnumExtensions.AsBindingFlags` | `System.Reflection.BindingFlags`, which the reflection helpers take now. Their default is the same as before: public and non-public, instance and static, with `FlattenHierarchy`. |
| `UnityLogger` | On desktop Unity writes a log itself: `Application.consoleLogPath`. Elsewhere `Application.logMessageReceivedThreaded` and a `StreamWriter`. |
| `ProgressBar` (editor) *(saved)* | `UnityEditor.Progress`. |

## Removed methods

| Removed | Use instead |
|---|---|
| `GetPointer(this T, string, out ulong)` and `GetPointer(this T, FieldInfo, out ulong)` on classes | A `fixed` statement or a pinned `GCHandle`. They threw in a CoreCLR player. The versions for structs stay. |
| `SetFieldValue` and `SetPropertyValue` with an expression, such as `x => x.Name` (4) | The versions with a name: `SetPropertyValue(nameof(Holder.Name), value)`. |
| `ObjectExtensions.GetFieldValue(Type, string)` and `GetPropertyValue(Type, string)` | The same in `TypeExtensions`, with the type in front: `typeof(Base).GetFieldValue<int>(instance, "field")`. |
| `ObjectExtensions.UnsafeAs<T>` | `System.Runtime.CompilerServices.Unsafe.As<T>(value)` |
| `StringExtensions.ToRelativePath` | `System.IO.Path.GetRelativePath(projectFolder, path)`; it returns the separators of the system. |
| `Vector2Extensions.OffsetTo`, `Vector3Extensions.OffsetTo` | `target - origin` |
| `TransformExtensions.TryGetForwardDistanceToHeight` | `new Plane(Vector3.up, -height).Raycast(new Ray(transform.position, transform.forward), out distance)`. When it returns false, the distance is not always 0. |
| `IEnumerableExtensions.Exclude` | LINQ's `Where` |
| `IDictionaryExtensions.TotalValueLength` | LINQ's `Values.Sum(a => a.Length)`, or a loop. |

## New

| Type | For |
|---|---|
| `RequestGuard`, `RequestVerdict`, `RateLimit` | Limits how often a player may ask a server for something, and lets each request through once. |
| `ModLoader`, `Mod` | Finds data mods, checks and orders them, and keeps the game running when one is broken. |

They were files to copy in the handbook. If you have such a copy, delete it after the update. Two names changed: `RequestGuard.Window` is `WINDOW`, `Mod.ManifestName` is `MANIFEST_NAME`.

# Migrating from v4 to v5

**Coming from v4 straight to v6?** Read this part first. What it calls back, kept or new can be gone again in v6, above all everything for FMOD and Netcode for GameObjects: the tables above win.

v5 turns the library into the UPM package `com.momsesimspcl.utilities` with no required third-party dependencies. This file lists every removed, replaced or renamed API. Sections marked *(PR 1)* come from the restructure, the others from the group pull requests that reworked one area each.

## Summary

Upgrade in this order:

1. **Install.** Unity 6000.6 or newer. Delete `Assets/Plugins/MomSesImSpcl`, then add the package from its git URL (see *Installation*). It needs only `com.unity.mathematics`; remove the hand-set scripting defines (`TMP`, `DOTWEEN`, …), except `FMOD` while FMOD for Unity is installed in `Assets/Plugins/FMOD` (*Third-party integrations*).
2. **Fix references and namespaces.** Asmdefs reference `MomSesImSpcl.Utilities` (the GUID of v4's `MomSesImSpcl` assembly is kept) and `MomSesImSpcl.Utilities.Editor`. Every `using MomSesImSpcl.*;` becomes `using MomSesImSpcl.Utilities;` or `using MomSesImSpcl.Utilities.Editor;`.
3. **Fix compile errors** with the tables below. Most are renames (`Math` → `MathUtility`, `MathFx` → `Easing`, `Draw` → `DebugDraw`, `ArrayPoolSlice` → `PooledArray`, …) or removed helpers that the platform already has (`Mathf`, operators, LINQ). Most helpers that wrapped a third-party package (DOTween, FMOD, UniTask, ZLinq, Netcode, Rewired, …) are gone (*Removed types*); the few that came back compile only when their plugin is installed (*Third-party integrations*).
4. **Move serialized data that doesn't carry over by itself.** Everything else loads unchanged.
   - `SerializedDictionary` fields: copy the data into a native `Dictionary` field (*Migrating SerializedDictionary data*).
   - `SelectableEntries`/`ReadonlySelectableEntries` (now `SelectableList<T>`): select the entries again.
   - `Letterbox`: set `maxAspectWidth`/`maxAspectHeight` again and delete the old bar images; `CameraHelper` components: remove them.
   - `RotationViewer` components become *Missing Script*: add a `TransformViewer`.
   - Loads by itself: `Float4Parameter` → `Optional<Vector4>`, `SerializedTuple<T>` → `SerializedTuple<T, T>`, `InterfaceReference`, `PositionViewer` → `TransformViewer`, `WeightedShuffleBag` outcomes.
5. **Check the behaviour changes** in each area's *Changed behaviour* list, above all: random helpers use `Unity.Mathematics.Random` and are main-thread only without a `ref Random` (group B), child searches use `activeInHierarchy` (group C), `EditorComponent`s are stripped from scenes at build time (group F), `WeightedShuffleBag` restarts its cycle after a load (group D).

| Area | Section |
|---|---|
| Package, assemblies, namespaces, removed types | *Installation* to *Behaviour changes* (PR 1) |
| Numeric, vector, quaternion and color extensions | Group A |
| Collection, string and reflection extensions | Group B |
| Utilities (`MathUtility`, `Easing`, `DebugDraw`, logging, `PlayerLoopHelper`, …) | Group E |
| Unity object extensions (`Transform`, `Camera`, `GameObject`, UI, …) | Group C |
| Components and editor | Group F |
| Data types | Group D |
| Third-party integrations (Netcode for GameObjects, FMOD) and what replaced the other plugin helpers | Group G |

## Installation *(PR 1)*

| v4 | v5 |
|---|---|
| `.unitypackage` export into `Assets/Plugins/MomSesImSpcl` | Package Manager → *Add package from git URL*: `https://github.com/MomSesImSpcl/Unity-Handbook.git?path=/utilities/Packages/com.momsesimspcl.utilities` |
| Unity 6000.0+ | Unity 6000.6+ |
| Assembly `MomSesImSpcl` (asmdef GUID `682192562fa5113408a38b895f98338f`, kept) | `MomSesImSpcl.Utilities` |
| Assembly `MomSesImSpclEditor` | `MomSesImSpcl.Utilities.Editor` |
| — | `MomSesImSpcl.Utilities.Odin.Editor` (the Odin `ChildLabelDrawer`): compiled only when `ODIN_INSPECTOR` is defined. The runtime `MomSesImSpcl.Utilities.Odin` of PR 1 is gone since group D. |
| Hand-set scripting defines `TMP`, `ANIMATION`, `DOTWEEN`, `FMOD`, `UNITASK`, `ZLINQ`, `NETCODE`, `REWIRED`, `STEAMWORKS_NET`, `VR_BUILD` and the one for protected integers | None, except `FMOD` for an FMOD install in `Assets` (*Third-party integrations*). Code that needs an optional Unity package compiles when the package is installed (`versionDefines`): `com.unity.ugui` (FPS, TMP and Selectable extensions), `com.unity.modules.animation` (AnimatorExtensions), `com.unity.modules.particlesystem` (ColorOverLifetimeExtensions). |
| Required packages: Mathematics, Collections, Burst, Netcode, TextMeshPro | Required: `com.unity.mathematics` only. |

## Namespaces *(PR 1)*

Every runtime type is now in `MomSesImSpcl.Utilities`; editor types are in `MomSesImSpcl.Utilities.Editor`.

| v4 | v5 |
|---|---|
| `MomSesImSpcl`, `MomSesImSpcl.Attributes`, `MomSesImSpcl.Components`, `MomSesImSpcl.Data`, `MomSesImSpcl.Extensions`, `MomSesImSpcl.Interfaces`, `MomSesImSpcl.Utilities.Comparers`, `MomSesImSpcl.Utilities.Logging` | `MomSesImSpcl.Utilities` |
| `MomSesImSpcl.Editor`, `MomSesImSpcl.Editor.CustomEditors`, `MomSesImSpcl.Editor.PropertyDrawers` | `MomSesImSpcl.Utilities.Editor` |

v4's `Math` and `Console` clashed with `System.Math` and `System.Console`; they are renamed to `MathUtility` and `EditorConsole` (group E).

## Removed types *(PR 1)*

### Third-party bound

| Removed | Dependency |
|---|---|
| `BankExtensions`, `EventInstanceExtensions`, `EventReferenceExtensions`, `ParameterDescriptionExtensions`, `BankReference`, `EventReferenceGuid`, `FMODParameter`, `ParameterLabel`, `SerializedGUID`, `SerializedParameterId`, `EventReferenceComparer`, `FMODHelper` | FMOD. `BankReference` and the parameter `PlayOneShot` overloads are back since group G (*Third-party integrations*); for the rest see the FMOD rows there. |
| `InputActionEventDataExtensions`, `CustomRewiredStandaloneInputModule`, `CustomRewiredStandaloneInputModuleEditor` | Rewired |
| `TweenExtensions`, `CameraShake`, `LightFlicker` | DOTween |
| `UniTaskExtensions` | UniTask |
| `ValueEnumerableExtensions` | ZLinq |
| The `AsEnum` extension for protected integers, their support in `AsEnumDrawer` | The package that defines the protected type. The drawer supports such fields again since group G, for any struct that converts to and from an integer (*Third-party integrations*). |
| `RpcTargetExtensions` | Netcode for GameObjects. Back since group G (*Third-party integrations*). |
| `PlatformDetector.Platform.SteamDeck` and its detection | Steamworks.NET |
| `RuntimeCodeExecutor`, `ICodeGenerator`, the bundled Roslyn, `System.Collections.Immutable`, `System.Reflection.Metadata` and `System.Runtime.CompilerServices.Unsafe` DLLs | Roslyn |
| `RegexTester`, `Title`, `Rotator`, `Test`, `SerializedSingletonMonoBehaviour<T>` | Odin Inspector |

### Replaced by built-ins

| Removed | Use instead |
|---|---|
| `Randomizer` | `Unity.Mathematics.Random`. Extensions for full-range `long`/`ulong`/`decimal`, `char` and `string` are in `RandomExtensions` (group E). |
| `PrimeNumberUseCase` and the prime seed table | A seed of your choice for `Unity.Mathematics.Random`. |
| `CustomPool<T>`, `ConcurrentCustomPool<T>`, `CustomPoolBase<C,T>`, `ObjectPools`, `PoolWrapperBase<T>`, `ConcurrentPoolWrapperBase<T>`, `StringBuilderPoolWrapper`, `ConcurrentStringBuilderPoolWrapper` | `UnityEngine.Pool.ObjectPool<T>` / `GenericPool<T>` / `ListPool<T>`; for strings `string.Concat` or a `StringBuilder` you own. |
| `MomSesImSpcl.Utilities.Pooling.ArrayPool<T>` (`Get`, `GetConcurrent`, `Return`, `ReturnConcurrent`, `LogArrayBuckets`) | `System.Buffers.ArrayPool<T>.Shared` (`Rent` returns an array of *at least* the requested length). |
| `ArrayExtensions.ReturnToArrayPool`, `ArrayExtensions.ReturnToConcurrentArrayPool`, `ArrayPoolExtensions.Rent` | `ArrayPool<T>.Shared.Return` / `Rent`. |

### Project-specific or unused

| Removed | Note |
|---|---|
| `SingletonMonoBehaviour<T>`, `InitializationMethod` | `CameraHelper` no longer derives from it; see *Components and editor (group F PR)*. |
| `CustomEventTrigger`, `CustomEventTriggerEditor`, `IFlag` | Use `UnityEngine.EventSystems.EventTrigger`. |
| `SwingingLineRenderer`, `IEventNotifier` | Demo component. |
| `IInit<P>` | Unused. |
| `ConcurrentObservableCollection<T>` | Not thread-safe as written (`ToArray` recursed forever). Wrap a `List<T>` in a lock and raise your own event. |
| `Edge`, `Element`, `LifeCycle` enums | Unused. |
| `NullChecker` | Editor debug helper. |
| `Updater`, `Version.txt` | The update check is gone; the Package Manager shows new versions. |
| `CustomScriptTemplates` | Moves to its own plugin. |
| Shaders `Front Face Only`, `Sprite Shadow`, `StencilReader`, `StencilWriter`; texture `White Pixel` | For sprite masking use `SpriteMask` + `SpriteRenderer.maskInteraction`; for a white texture `Texture2D.whiteTexture`. |
| `DOTween Ease Effects.txt`, `NetworkCallbacksOrder.txt`, `Scripting Define Symbols.txt` | Notes for removed dependencies. |

## Moved *(PR 1)*

| v4 | v5 |
|---|---|
| `SelectableEntry<V>`, `SelectableEntries<V>`, `ReadonlySelectableEntry<V>`, `ReadonlySelectableEntries<V>` | Replaced by `SelectableList<T>` (group D). |
| `ChildLabelDrawer` (Odin) | Assembly `MomSesImSpcl.Utilities.Odin.Editor`. `ProgressBar` and a plain `ChildLabelDrawer` are back in `MomSesImSpcl.Utilities.Editor` (group F). `SerializedTupleDrawer<T>` and `ReadonlySelectableEntryDrawer` are replaced by plain drawers (group D). |
| `ChildLabelAttribute`, `TupleLabelsAttribute` | Now compiled without Odin too. |
| `RuntimeInitializeOnLoadOrder.txt` | `Documentation~/RuntimeInitializeOnLoadOrder.md`, corrected (group F). |

## Removed members *(PR 1)*

| Type | Removed | Use instead |
|---|---|---|
| `BoolExtensions` | `Reverse` | `!b` |
| `ByteExtensions` | `AsFloat` | Implicit conversion. |
| `DoubleExtensions` (type removed) | `HasSign` | `d < 0` |
| `FloatExtensions` | `Approximately` | `Mathf.Approximately` |
| `FloatExtensions` | `AsBool`, `AsInt`, `AsUInt` | `f != 0f`, `(int)f` / `Mathf.RoundToInt`, `(uint)f` |
| `FloatExtensions`, `IntExtensions`, `LongExtensions`, `SByteExtensions`, `ShortExtensions` | `HasSign` | `x < 0` |
| `IntExtensions` | `AsBool`, `AsFloat` | `i != 0`, implicit conversion. |
| `Float3Extensions` | `AsVector3`, `WithXYZ` (both overloads) | Implicit `float3` → `Vector3`; `new float3(...)`. |
| `Vector2Extensions` | `Divide(float)`, `Multiply(float)`, `Plus(Vector2)`, `Minus(Vector2)`, `Set(Vector2)`, `ToVector3`, `ToQuaternion`, `WithXY` (both overloads) | Operators, implicit conversion, `Quaternion.Euler`, `new Vector2(...)`. |
| `Vector3Extensions` | `Divide(float)`, `Multiply(float)`, `Plus(Vector3)`, `Minus(Vector3)`, `Set(Vector3)`, `ToVector2`, `ToQuaternion`, `WithXYZ` (both overloads) | Operators, implicit conversion, `Quaternion.Euler`, `new Vector3(...)`. |
| `QuaternionExtensions` | `Multiply(Axis, float)`, `Divide(Axis, float)` | Euler-angle arithmetic wraps at 360°; build the rotation with `Quaternion.Euler` / `AngleAxis`. |
| `ColorExtensions` | `BlendColors(Color, string, float)` | `BlendColors(Color, Color, float)` |
| `ICollectionExtensions` | `LastIndex` | `Count - 1` |
| `IDictionaryExtensions` | `Flatten` (both overloads) | `dict.Values.SelectMany(...)` |
| `IEnumerableExtensions` | `FindIndexParallel` (returned 0 for "no match"), `ToSerializedDictionary` | A loop; `enumerable.ToDictionary(...)` in a `[SerializeField] Dictionary<K,V>` (group D). |
| `IListExtensions` | `Populate` | `ICollectionExtensions.Populate` |
| `StringExtensions` | `RemoveString`, `ToURLString` | `string.Replace(value, string.Empty, comparison)`, `Uri.EscapeDataString`. |
| `UriExtensions` (type removed) | `ToHyperLink` | `uri.OriginalString.ToHyperlink(...)` |
| `GenericExtensions` | `AsBool`, `ToMemoryStream` | `!= null` (or the implicit `bool` of `UnityEngine.Object`); `new MemoryStream(encoding.GetBytes(...))`. |
| `ObjectExtensions` | `As<T>`, `To<T>` | `as T`, `(T)` |
| `ExceptionExtensions` | `CustomMessage` | Throw a new exception with the original as `innerException`. |
| `RectTransformExtensions`, `TransformExtensions` | `ToWorld(Func<...>)` | `transform.TransformPoint(...)` |
| `TransformExtensions` | `GetPointAtDistance`, `Rotation2D`, `LocalRotation2D` | `t.position + t.forward * d`; `Quaternion.Euler`. |
| `ArrayPoolSlice<T>` | Implicit conversions to `int` and `T[]` | `.Length`, `.Array` of `PooledArray<T>` (group D). |
| `Float4Parameter` | Implicit conversions to `Vector2/3/4`, `Quaternion`, `bool` | `Optional<Vector4>` (group D). |
| `SerializedKeyValuePair<K,V>` | Copy constructor | Structs copy by assignment. |
| `FPSCounter` | Implicit conversions to `float`, `int`, `uint`, `string` | `FloatFPS()`, `IntFPS()`, `ToString()` (the conversions copied the struct and lost the smoothing state). |
| `Math` | `CeilAbsolute` | `Mathf.Ceil(Mathf.Abs(x))` |
| `CombinedBindingFlags` | `PublicInstanceFlattened`, `PublicInstanceFlattenedIgnoreCase`, `NonPublicInstanceFlattened`, `NonPublicInstanceFlattenedIgnoreCase`, `AllInstanceFlattened`, `AllInstanceFlattenedIgnoreCase` | `FlattenHierarchy` only affects static members; use the non-flattened value. |
| `PlatformDetector` | `InputSource`, `GetInputSource`, `TVOSDeviceFamilyOverride` | Read the input actually in use from the Input System. tvOS now always maps to `DeviceFamily.Console`. |
| `PositionViewer` | Odin button `Center` | Dropped: `TransformViewer` (group F) only shows values. |

## Behaviour changes *(PR 1)*

- Odin-only inspector attributes (`ReadOnly`, `FoldoutGroup`, `HideLabel`, `InlineProperty`, `ShowIf`, …) were removed from shared types (AngleFinder, Letterbox, Position/RotationViewer, Float4Parameter, HDRColor, InterfaceReference, ReferenceType, SerializedKeyValuePair, SerializedTuple, WeightedShuffleBag). Plain `PropertyDrawer`s replace them in the group PRs. `[TupleLabels]` is drawn again since group D.
- `CameraExtensions.CalculateFrustumPoints` returns a new `Vector3[4]` instead of an array from the removed pool.
- `Filename.EscapeFilename` no longer throws `NullReferenceException` (the v4 pool it used was never created).

## Numeric, vector, quaternion and color extensions *(group A PR)*

`[MethodImpl(AggressiveInlining)]` was removed from these files: it was applied without measurements.

### Renamed

| v4 | v5 | Note |
|---|---|---|
| `BoolExtensions.AsSignedInt` | `ToSign` | Same result: `true` 1, `false` -1. |
| `RectExtensions.Extends` | `Extents` | Matches `Bounds.extents`. |
| `Vector2Extensions.Angle`, `Vector3Extensions.Angle` | `ScreenHeadingTo` | Heading of `target - origin` with Y pointing down; not the angle between two directions like `Vector2.Angle`. |
| `Vector2Extensions.Direction`, `Vector3Extensions.Direction` | `OffsetTo` | Returns `target - origin`, not normalized. |
| `Greater`, `Smaller` (Vector2, Vector3) | `AnyGreaterThan`, `AnyLessThan` | True when any component compares true. |
| `GetBiggest`, `GetSmallest` (Vector2, Vector3) | `ComponentMax`, `ComponentMin` | Seeded from the first element (v4 seeded with 0); throw `InvalidOperationException` on empty input; new `ReadOnlySpan<T>` overloads that don't allocate. |
| `Float3Extensions.ToQuaternion` | `EulerDegreesToQuaternion` | Unity's Z, X, Y order. |
| `NumericEnumerator` | `IntEnumerator`, `LongEnumerator` | `Current` is `int` for `int` and `Range`, `long` for `long`. |

### Removed

| Removed | Use instead |
|---|---|
| `FloatExtensions.Clamp` | `Mathf.Clamp` |
| `Float3Extensions.Normalize` | `math.normalize`, or `math.normalizesafe` for zero vectors. |
| `Vector2Extensions.Diagonal` | `Vector2.magnitude` |
| `Distance` (Vector2, Vector3) | `Vector2.Distance`, `Vector3.Distance` |
| `Multiply(Vector2)`, `Multiply(Vector3)` | `Vector2.Scale`, `Vector3.Scale` |
| `PlaneExtensions.ProjectPointOnPlane` (type removed) | `Plane.ClosestPointOnPlane`. v4 had the sign of `distance` wrong. |
| `ColorExtensions.BlendColors(Color, Color, float)` | `Color.LerpUnclamped(a, b, t)`; v4 returned a hex string without alpha. |
| `ColorExtensions.ByteToFloat` | `Color32` and its implicit conversion to `Color`. |
| `ColorExtensions.ToHex` | `"#" + ColorUtility.ToHtmlStringRGB(color)`; v4 didn't clamp HDR values. |
| `QuaternionExtensions.WithXYZ` | `Quaternion.Euler(x, y, z)`; the receiver was ignored. |
| `foreach` over `byte`, `sbyte`, `short`, `ushort`, `uint` (types `ByteExtensions`, `SByteExtensions`, `ShortExtensions`, `UShortExtensions`, `UIntExtensions` removed) | Cast to `int`, or a `for` loop. |

### Changed signatures

| v4 | v5 |
|---|---|
| `Vector2.Clamp(xMin, xMax, yMin, yMax)` | `Clamp(Vector2 min, Vector2 max)` |
| `Vector2.GetPointAround(Vector3 direction, radius, angle, visualize)` | `GetPointAround(radius, angleDegrees)`: a 2D circle, angle counter-clockwise from +X. v4 built a 3D offset and dropped Z, which shrank the radius. |
| `Vector3.GetPointAround(direction, radius, angle, visualize)` | `GetPointAround(normal, radius, angleDegrees)`: the editor visualization is gone (call `Draw.Angle` yourself); a zero normal throws `ArgumentException` instead of logging. |
| `TrimTrailingZero(string format)`, `TrimTrailingZero(CultureInfo, string format)` | `TrimTrailingZero(IFormatProvider provider = null)`. Prints every significant fractional digit; integer zeros stay (`100` was `"1"`), the culture's separator is used (de-DE gave `"5,"`), and `float` no longer prints binary noise. |
| `IntExtensions.AsEnum<T>() where T : Enum` | `where T : unmanaged, Enum`. 1-, 2- and 8-byte enums now get the right value (v4 read past the `int` for `long` enums). |
| `Vector3.HasReachedTarget(..., float _PercentageOffset)` | Parameter renamed `_Fraction`. |
| `float.Oscillate(speed, amplitude, invert, noise, sineFrequency)` | `Oscillate(float time, in OscillationSettings settings)`, using the X axis of the settings. |
| `Vector2.Oscillate(speed, xAmp, yAmp, ...)`, `Vector2.Oscillate(startTime, speed, ...)` | `Oscillate(float time, in OscillationSettings settings)` |
| `Vector3.Oscillate(speed, xAmp, yAmp, ...)`, `Vector3.Oscillate(startTime, speed, ...)` | `Oscillate(float time, in OscillationSettings settings)`. Z now oscillates too; set `Amplitude.z` to 0 to keep it still. |
| `float3.Oscillate(realtimeSinceStartup, startTime, speed, fadeIn, ...)` | `Oscillate(float time, in OscillationSettings settings)` |

`time` is the seconds since the oscillation started; nothing reads `Time.realtimeSinceStartup` any more. `OscillationSettings` is serializable, so it can be set in the Inspector; start from `OscillationSettings.Default` (a `default` instance never moves).

### Changed behaviour

- `foreach (var i in n)` over `int` and `long` yields `0` to `n - 1`. v4 yielded `1` to `n`, and an end of `long.MaxValue` never stopped.
- `foreach (var i in a..b)` yields `a` to `b - 1`; the end is exclusive, like C# ranges. v4 included `b`.
- `foreach` over a `Range` with an index counted from the end (`^`), including an open end (`a..`), throws `ArgumentException`; v4 ignored the `^`. Use the new `Range.Iterate(int length)`: `(^3..).Iterate(10)` yields 7, 8 and 9.

### Fixed

- `Vector3Extensions.Max` returned `x`; it now returns the largest component.
- `QuaternionExtensions.WithZ` set the Y angle.
- `QuaternionExtensions.WithXY`/`WithXZ`/`WithYZ` set the angles one after another, so Unity's re-decomposition changed the result for X past 90°. They now build one `Quaternion.Euler`.
- `QuaternionExtensions.Plus`/`Minus`/`Set` read `eulerAngles` once; `Plus`/`Minus` on `Axis.Y` and `Axis.Z` are exact `AngleAxis` rotations.
- `Vector3Extensions.Get3DLookAtRotation` returned NaN when the direction was parallel to `Vector3.right` and the up vector.
- `float.Oscillate` negated the value itself when inverted, and shrank the amplitude by the value's size. It now adds an offset within `±Amplitude.x`.
- `float3.Oscillate` returned NaN without a fade-in (division by a zero duration), and its noise was biased because `snoise` is already `-1` to `1`.

## Collection, string and reflection extensions *(group B PR)*

### Random helpers

`Unity.Mathematics.Random` replaces `UnityEngine.Random` in every random helper. Each helper uses the new `SharedRandom.Instance` (main thread only; `SharedRandom.Reseed(seed)` makes runs repeatable), and each has an overload that takes `ref Random` for deterministic or job code. The helpers that pick several elements now fill a caller-provided `Span<T>` instead of returning a lazy `IEnumerable<T>`, and never change the source.

| v4 | v5 |
|---|---|
| `GetRandom(uint amount, bool canContainDuplicates)` (IEnumerable, IList, array) | `GetRandom(Span<T> destination, bool allowDuplicates)`. Fills the whole span. v4 shuffled the caller's list for unique picks. Throws `InvalidOperationException` when there aren't enough unique elements. |
| `GetRandomAmount(int maxAmount)` (IEnumerable, IList, array) | `int GetRandomAmount(Span<T> destination)`: picks 1 to `min(count, destination.Length)` unique elements, inclusive (v4 never reached the maximum), and returns how many. |
| `GetWeightedRandom(Func<T,V>, IDictionary<V,uint>, uint amount, bool)` | `GetWeightedRandom(Func<T,K>, IDictionary<K,uint>, Span<T> destination, bool allowDuplicates)`. v4 favoured the element after each weight boundary. |
| `GetRandom()` on an empty collection | Throws `InvalidOperationException` (v4 threw `ArgumentOutOfRangeException` or `IndexOutOfRangeException`). |

### Renamed

| v4 | v5 | Note |
|---|---|---|
| `ClassExtensions`, `StructExtensions` (`Bold`, `Color`, `Italic`, `Underline`, `OrNull`) and the string overloads in `StringExtensions` | `RichTextExtensions` | One unconstrained generic set for strings, structs and classes. `OrNull` also returns `"null"` for a destroyed `UnityEngine.Object`. |
| `StringExtensions.ConvertToTitleCase` | `ToTitleCaseInvariant` | |
| `StringExtensions.GetCommonCharacters` | `CommonPrefix` | |
| `StringExtensions.TrimStart(int maxAmount, char)` | `TrimStartMax` | Avoids the clash with `string.TrimStart`. |
| `IEnumerableExtensions.Take(params int[])` | `ElementsAt` | Avoids the clash with LINQ's `Take`. Returns the elements in the order of the indices; throws `ArgumentOutOfRangeException` for an index out of range. |
| `IEnumerableExtensions.For` | `ForEachWithIndex` | |
| `IListExtensions.Dequeue` | `RemoveFirst()` | |
| `IListExtensions.TryDequeue` | `TryRemoveFirst` | |
| `IListExtensions.Remove(Predicate<T>)` | `RemoveFirst(Predicate<T>)` | Avoids the clash with `ICollection<T>.Remove`. |
| `IDictionaryExtensions.Count` | `TotalValueLength` | Avoids the clash with LINQ's `Count`. |
| `DateTimeExtensions.EstimateTime(currentStep, totalSteps, lastUpdate)` | `EstimateRemaining(completedSteps, totalSteps)` | See *Fixed*. Returns `TimeSpan?`: `null` before the first completed step. |
| `SpanExtension` (file and type) | `SpanExtensions` | |
| `SpanExtensions.FirstOrDefault` | `TryFirst(..., out T)` | |
| `TypeExtensions.GetEnumCount(Type)`, `GetEnumValues<T>(Type)` | `EnumInfo<E>.Count`, `EnumInfo<E>.Values` | Cached once per enum; `Values` is a `ReadOnlySpan<E>` without a copy. |
| `CombinedBindingFlags.AllInstDeclaredIgnoreCase` | `AllDeclaredIgnoreCase` | Same flags; it covers static members too. |

### Removed

| Removed | Use instead |
|---|---|
| `QueueExtensions.TryDequeue`, `TryPeek` | The built-in `Queue<T>.TryDequeue` and `TryPeek`. |
| `AscendingComparer<T>`, `DescendingComparer<T>` (public structs) | `Comparer<T>.Default`; for descending order, `SortDescending()`. |
| `ArrayExtensions.SortAscending<T>()` and `(start, length)`, `ListExtensions.SortAscending<T>()` | `Array.Sort(array)`, `Array.Sort(array, start, length)`, `list.Sort()`. |
| `Median` on `IList<T>` and arrays | `IEnumerable` `Median` (see *Changed signatures*). |
| Array and `IEnumerable` wrappers of `PrettyJson`/`PrintPretty` | The `IList<T>` versions in `PrettyPrintExtensions`; arrays are `IList<T>`. |
| `StringExtensions.HexToRGB` | `ColorUtility.TryParseHtmlString`. |
| `StringExtensions.IsEmptyOrWhitespace` | `string.IsNullOrWhiteSpace`. |
| `ExceptionExtensions.CustomMessage` | `new XException(message, inner)`, or `Exception.Data`. v4 wrote the private `_message` field. |
| `DirectoryInfoExtensions.DeepCopy(source, target)` without excludes | The merged `DeepCopy(source, target, params string[] exclude)`; call it without excludes. |
| `TypeExtensions.ImplementsInterface(Type, Type)` | The merged `ImplementsInterface(Type, Type, params Type[])`; call it without type arguments. |

### Changed signatures

| v4 | v5 |
|---|---|
| `decimal Median<T>(bool sort)` | `double Median()` for `int`, `long` and `double`, `float Median()` for `float`. Sorts a pooled copy; the input is never changed. Throws `InvalidOperationException` when empty. |
| `ExtractAfter`/`ExtractBefore` (two overloads each, `int length` and `bool rightToLeft` in different orders) | One each: `(pattern, uint occurrence = 1, bool rightToLeft = false, int length = 0)`. |
| `ExtractBetween` (two overloads) | One: `(start, end, uint occurrence = 1, bool rightToLeft = false)`. Each pattern keeps its own alternation, and the content may span line breaks. |
| `RemoveCharacters(IEnumerable<char>, StringComparison)`, `RemoveCharacters(StringComparison, params char[])` | `RemoveCharacters(ReadOnlySpan<char>)`; a string converts to it. |
| `RemoveStrings(string[], StringComparison)` | `RemoveStrings(IEnumerable<string>, StringComparison)` |
| `ReplaceLast(old, new)` | `ReplaceLast(old, new, StringComparison = Ordinal)` |
| `ToHyperlink(object? content, int? line)` | `ToHyperlink(string? content, int? line)` |
| `ArrayExtensions.SortAscending/SortDescending(Func<T,V>)` and `ListExtensions` equivalents | Same, with the key type parameter named `K`. |
| `ICollectionExtensions.Populate<T,N>(N count, Func<T>)` | `Populate<T>(int count, Func<T>)`; throws `ArgumentOutOfRangeException` for a negative count. |
| `ObjectPool<T>.PreloadAsync(prefab, count, parent, position, rotation)` returning a `Task`, for `MonoBehaviour`s | `IObjectPool<T>.PreloadAsync(prefab, count, parent, position, rotation, CancellationToken = default)` returning an `Awaitable`, for any `Component`. |
| `GetPointer<T>(ref T, string) where T : unmanaged` | `where T : struct` |
| `GetPointer<T>(ref T, FieldInfo)`, `GetPointer<T>(T, FieldInfo)` returning `IntPtr` | Return `void*`. The class overloads take `out ulong gcHandle`: the object stays pinned until you pass it to `UnsafeUtility.ReleaseGCObject`. New `GetPointer<T>(T, string, out ulong)`. |
| `SetFieldValue`/`SetPropertyValue<T,V>(this T, ...)` | `where T : class`, plus new `this ref T` overloads `where T : struct` that change the caller's variable. |
| `UnsafeAs<T>(this object)` | `where T : class` |
| `GetFieldValue`/`GetPropertyValue<V>` | Return `V?`. |

### Changed behaviour

- `TryGet` (arrays, `IList<T>`) returns false for a negative index instead of throwing, and true for a valid index that holds `null` or `default`.
- `IListExtensions.Move(T item, int newIndex)` returns `bool`: false, with the list unchanged, when the item isn't in it. v4 inserted it.
- `SortDescending` sorts `null` last.
- `PreloadAsync` releases objects the pool didn't create: `ObjectPool<T>.CountAll` doesn't include them, so `CountActive` goes negative, and copies beyond `maxSize` are destroyed.
- `StringExtensions.ToRelativePath` accepts either separator and throws `ArgumentException` when the folder isn't in the path. It also works off the main thread in the editor.
- `RemoveSpecialCharacters` keeps non-ASCII letters and digits (`ä`, `日`); `RemoveNonDigits` keeps only ASCII `0` to `9`.
- `RemoveWhitespaces` removes every `char.IsWhiteSpace` character (tabs, line breaks, non-breaking spaces), not only `' '`.
- `RemoveRichText` also removes TextMesh Pro tags (`<s>`, `<size=…>`, `<#FFF>` and more) and keeps tags it doesn't know.
- `CamelCaseSpacing` keeps acronyms together (`maxHTTPRetries` gives `max HTTP Retries`).
- `EscapeRichText` inserts a zero-width space (`U+200B`) after every `<` instead of swapping the letters of `b`, `i`, `u` and `a` tags for Greek look-alikes, so it escapes every tag. The result differs from the input by invisible characters: copied text contains them, and comparing it with the original fails.
- `RemoveRubyText` accepts tags with attributes and in any letter case, end tags that HTML lets you leave out, and `rtc` elements. It no longer removes other tags that start with `ruby` (v4 matched `<ruby.*?>`).
- `EnumExtensions.ToSByte` … `ToULong` throw `ArgumentException` on a size mismatch in every build, not only in the editor. `GetName` caches the names and no longer boxes.
- `GetFieldValue`/`GetPropertyValue` return `null` for a `null` member value; v4 threw `NullReferenceException`.
- `SetFieldValue`/`SetPropertyValue` no longer log when the member is missing; they return false. The reflection helpers cache member lookups.
- `ImplementsInterface` throws `ArgumentException` when the second type isn't an interface (v4 also returned true for base classes), finds closed generic interfaces such as `IList<int>`, and with no type arguments accepts any (v4 threw).
- `GetMemberName` unwraps conversions, so `_x => (object)_x.Health` works.
- `DeepCopy` skips a target inside the source, compares exclude paths case-insensitively on Windows and macOS, resolves relative excludes against the source, doesn't follow symbolic links or junctions, and throws `ArgumentException` when source and target are the same.
- `PrettyJson` writes a JSON array (`[` … `]`), escapes quotes, backslashes and control characters, and writes numbers and booleans unquoted and collections as arrays.
- `PrintPretty(_AddNewLineAtEnd: false)` separates the lines and leaves out only the final line break; v4 joined every element into one line. An entry that isn't a member access is named after its expression instead of throwing.

### Fixed

- `NthIndexOfLast` threw after a match at index 0.
- `GetPointer` returned a pointer from inside a `fixed` block, used marshaled instead of managed field offsets, and used Reflection.Emit, which fails under IL2CPP. It is now built on `UnsafeUtility`.
- `SetFieldValue`/`SetPropertyValue` on a struct changed a boxed copy and returned true; on a read-only auto-property of an instance they threw `TargetException`.
- `EstimateTime` counted the time since the last update twice, divided by one step too many, and overflowed when the current step passed the total.
- `DeepCopy` recursed until the path was too long when the target was inside the source.
- `PrettyJson`/`PrintPretty` compiled every entry once per element and built the text with `string +=`; they now compile each entry once and use a `StringBuilder`.

## Utilities *(group E PR)*

### Renamed

| v4 | v5 | Note |
|---|---|---|
| `Math` | `MathUtility` | Avoids the clash with `System.Math`. |
| `MathFx` (file `Mathfx.cs`) | `Easing` | Easing curves only, as `float` → `float` functions; see *Removed* and *Changed behaviour*. `Damp` and `SmoothClamp` moved to `MathUtility`. |
| `Math.UnsignedToSignedAngle(Vector3)` | `MathUtility.ToSignedAngles(Vector3)` | |
| `Draw` | `DebugDraw` | |
| `Draw.Square(Vector2, Vector2, Vector2, Vector2, ...)` | `DebugDraw.Quad(Vector3, Vector3, Vector3, Vector3, ...)` | Vector2 arguments still convert. New `DebugDraw.Rect(Rect, color, duration, z)`. |
| `Console.Clear` (runtime assembly) | `MomSesImSpcl.Utilities.Editor.EditorConsole.Clear` | Editor assembly; avoids the clash with `System.Console`. |
| `PlayerLoopHelper.AddStaticLoop(parentType, type, update)` | `bool TryAdd(parentType, type, update)` | See *Changed behaviour*. |
| `PlayerLoopHelper.RemoveStaticLoop(parentType, type)` | `bool TryRemove(type)` | Searches the whole loop; the parent isn't needed. |
| `PlayerLoopHelper.PrintCurrentPlayerLoops(bool onlyUnityLoops)` | `string Describe(bool topLevelOnly)` | Returns the text instead of logging it, indented by depth; available in players too. |
| `TimeResolution.MilliSeconds`, `MicroSeconds`, `NanoSeconds` | `Milliseconds`, `Microseconds`, `Nanoseconds` | .NET naming. |
| `Benchmark.GetTime`, `GetSeconds`, `GetMilliSeconds`, `GetMicroSeconds`, `GetNanoSeconds`, `GetTicks`, `GetTimeAndMemory` | `Benchmark.Start(TimeResolution resolution = Auto)` | `using (Benchmark.Start()) { ... }` still logs at the end of the block. |
| `FPSCounter.FloatFPS()`, `IntFPS()` | `FPSCounter.Update(unscaledDeltaTime)` once per frame, then `Fps` / `RoundedFps` | See *Fixed*. |
| `Filename` (`EscapeFilename`, `UnescapeFilename`) | `FilenameEscaper` (`Escape`, `Unescape`) | See *Changed behaviour*. |
| `CallerInfo.GetCallerInfo()` | `CallerInfo.Capture()` | `CallerInfo` is a `readonly struct` with `FilePath`, `MemberName` and `LineNumber`; the text is built only by `ToString()`. |
| `UnityLogger.EnableLogger(params LogType[] exclude)` | `UnityLogger.Start(params LogType[] exclude)` or `Start(filePath, params LogType[] exclude)` | Starts immediately; new `Stop()`, `IsRunning`, `FilePath`. |

### Removed

| Removed | Use instead |
|---|---|
| `Math.Approximately(float, float)` | `Mathf.Approximately`. The `Vector3` and `double` overloads stay. |
| `Math.CeilNormal` | `math.sign` (Unity.Mathematics). `Mathf.Sign(0)` returns 1, so it isn't a drop-in. |
| `Math.GetBigger` | `Mathf.Max` or `System.Math.Max`. |
| `Math.NearestPointLine` | `start + Vector3.Project(point - start, end - start)`. `MathUtility.NearestPointClamped` stays for segments. |
| `Math.SignedToUnsignedAngle` | `Mathf.Repeat(angle, 360f)`. |
| `Math.UnsignedToSignedAngle(float)` | `Mathf.DeltaAngle(0f, angle)`. |
| `MathFx.CLerp` | `Mathf.LerpAngle`. |
| `MathFx.Hermite` (all overloads) | `Mathf.SmoothStep` (clamps `t`, v4 didn't). |
| `MathFx.Lerp` | `Mathf.LerpUnclamped`. |
| `MathFx.SinErp`, `CosErp` | `Easing.SineOut(t)`, `Easing.SineIn(t)` with any lerp. |
| `MathFx.BErp` | `Easing.ElasticOut(t)` (a different overshooting curve; see *Changed behaviour*). |
| `MathFx.Bounce` | `Easing.BounceOut(t)` (a different curve; see *Changed behaviour*). |
| `MathFx.SmoothSin` | `Easing.SineWave(t)`. |
| `Vector2`/`Vector3` overloads of the `MathFx` curves | `Vector3.LerpUnclamped(a, b, Easing.X(t))`. |
| `Vector2`/`Vector3` overloads of `MathFx.SmoothClamp` | `MathUtility.SmoothClamp` per component. |
| `Benchmark.Run` | The Unity Performance Testing package (`com.unity.test-framework.performance`, built into Unity 6000.6): `Measure.Method(...).WarmupCount(...).MeasurementCount(...).GC().Run()` in a `[Test, Performance]`, on the main thread. `Tests/Performance` has examples. |
| `CallerInfo` implicit conversion to `string`, `CallerInfo.FormatCallerInfo` | `ToString()`, `ToString(bool hyperlink)`. |
| `PlatformDetector.Platform.WindowsHandheld` | Windows 10 Mobile is gone; Universal Windows Platform reports `Platform.Windows`. The values after `Server` move down by one. |

### Changed signatures

| v4 | v5 |
|---|---|
| `Axis` (`X = 0` … `XYZ = 6`) | `[Flags]`: `X = 1`, `Y = 2`, `XY = 3`, `Z = 4`, `XZ = 5`, `YZ = 6`, `XYZ = 7`. Test one axis with `(axis & Axis.Y) != 0`. `default(Axis)` is no longer `X`; serialized values change. |
| `MathFx.Damp(start, end, smoothing, speed)` | `MathUtility.Damp(current, target, smoothing, deltaTimeSeconds)`. Same formula; the parameter says what it must be. The `Quaternion` overload uses `Slerp`. |
| `Draw.Circle(center, direction, radius, color, duration)` | `DebugDraw.Circle(center, normal, radius, color, duration, segments = 64)` |
| `Draw.Sphere(position, radius, color, duration)` | `DebugDraw.Sphere(center, radius, color, duration, segments = 32)` |
| `Draw.Spheres(IEnumerable<Vector3>, ...)` | `DebugDraw.Spheres(ReadOnlySpan<Vector3>, ...)`; arrays convert implicitly, a `List<T>` with `ToArray()`. |
| `Benchmark` (logs only) | Also exposes `Elapsed` (`TimeSpan`), `HeapGrowthBytes`, `IsStarted` and `ToString()`. |
| `PlatformDetector.GetCurrentPlatform` (`#if` chain) | Same signature, decided at runtime from `Application.platform`. |

### Changed behaviour

- `DebugDraw` methods are `[Conditional("UNITY_EDITOR")]`: calls, including their arguments, are compiled out of player builds.
- `DebugDraw.Sphere` draws three great circles (like `Gizmos.DrawWireSphere`) instead of a 2,736-line grid.
- `Easing` curves are new formulas, written for this package (decision 9): `ElasticOut(t) = 1 - cos(3πt)·(1-t)³`, `BounceOut(t) = 1 - |cos(2.5πt)|·(1-t)²`. Both go from 0 to 1. v4's `Bounce(t)` was a bounce height that returned to 0 at `t = 1`; v4's `BErp` overshot with a different shape.
- `Easing.SineWave(t)` goes 0 → 1 → 0 over one period, starting at 0. v4's `SmoothSin` started at the end value and stayed flat at the start value for half of each cycle (the lerp clamped it).
- `MathUtility.SmoothClamp(value, min, max)` returns a value in `[min, max]`; v4 returned the normalized `0..1` value. `min == max` returns `min` instead of NaN.
- `MathUtility.LinearToDecibel` treats gains below `1e-7` (including `0` and negative values) as `1e-7`, so the result is at least -140 dB. v4 returned -144 dB for exactly 0, NaN for negative gains, and far less than -144 just above 0.
- `MathUtility.GreatestCommonDivisor` never returns a negative value.
- `PlayerLoopHelper.TryAdd` finds the parent at any depth (e.g. `Update.ScriptRunBehaviourUpdate`), returns false instead of logging when the parent is missing, and returns false when the type is already in the loop (v4 added a second copy). In the editor, systems added in Play Mode are removed when Play Mode exits; v4's stayed and kept running in Edit Mode.
- `PlatformDetector.GetCurrentPlatform` returns `Platform.Editor` in the editor, whatever the build target, and `Platform.Server` for Dedicated Server builds; Switch 2 reports `Platform.Switch`. In Web builds, `GetCurrentDeviceFamily` uses `Application.isMobilePlatform`.
- `Benchmark` no longer forces a garbage collection at the start (v4's `GetTimeAndMemory` stalled the frame). The memory figure is the growth of the managed heap (`GC.GetTotalMemory`), counted over all threads; it drops when a collection runs in between. Unity's Mono has no per-thread allocation counter. `default(Benchmark)` reports nothing instead of the time since timestamp 0.
- `FilenameEscaper` escapes the same characters on every platform: control characters, `< > : " / \ | ? *`, and `$`, the escape character itself. v4 used `Path.GetInvalidFileNameChars()`, so a name escaped on macOS or Linux could still be invalid on Windows. `Unescape` keeps a `$` that doesn't start a `$XX$` sequence instead of throwing `FormatException`.
- `CallerInfo.ToString()` reads `File.cs:42 Member`; v4 wrote `File.Member:42`, presenting the file name as a class name. In the editor it is still a Console link.
- `UnityLogger` writes to `Application.persistentDataPath/Log.txt` by default (v4: next to `Application.dataPath`, read-only on Android, iOS and signed macOS apps), synchronously and in order on the logging thread (v4 used `async void`, which could reorder entries). It stops on `Application.quitting`, which in the editor also fires when Play Mode exits.
- `RichTextColor` tags use lowercase names (`<color=red>`), as Unity's documentation lists them; v4 wrote `<color=Red>`.
- `EditorConsole.Clear` throws `InvalidOperationException` when Unity's internal `LogEntries.Clear` is missing, instead of a `NullReferenceException`.

### Added

- `RandomExtensions` on `Unity.Mathematics.Random`, for what v4's `Randomizer` had and `Random` lacks (decision 2): `NextULong()`, `NextLong()` over the full range; `NextULong(min, max)`, `NextLong(min, max)` in `[min, max)` without modulo bias; `NextDecimal()` in `[0, 1)` and `NextDecimal(min, max)`; `NextChar()` (never a surrogate), `NextChar(alphabet)`; `NextString(length)`, `NextString(length, alphabet)`. Use them on your own `Random` or on `SharedRandom.Instance`. An empty range returns the minimum (v4 threw `DivideByZeroException`).
- `PlayerLoopHelper.Contains(type)`, `MathUtility.Damp(Vector2, ...)`.

### Fixed

- `DecibelToLinear` returned `dB × 10^(dB/20)`: 0 dB gave 0 instead of 1, -6 dB gave -3.
- `NearestPointClamped` and `NearestPointLine` returned NaN for a segment of zero length.
- `UnsignedToSignedAngle` left angles below -180 unwrapped (-270 stayed -270 instead of 90).
- `MathFx.Bounce` used 6.28 for 2π.
- `Draw.Circle` never drew the segment from 0° to 1°; `Draw.Sphere` overshot the poles.
- `FPSCounter` advanced the average on every read, so reading twice per frame counted that frame twice; it started from a frame time of 0, so the first frames read up to ten times too high; the smoothing depended on the frame rate. `Update` now weights each frame by its duration (time constant `smoothingSeconds`, default 0.5 s) and the first frame sets the average. The `FPS` component sets its text only when the rounded value changes.
- `PlatformDetector`: the editor reported the build target's platform; the WebGL branch imported `IsMobileDevice`, but v4's `PlatformDetector.jslib` exports `IsHandheldDevice` (link error).
- `PlayerLoopHelper.AddStaticLoop` searched only the top-level phases.
- `Filename.EscapeFilename` didn't escape `$`, so `a$41$b` came back from `UnescapeFilename` as `aAb`; `UnescapeFilename` threw `FormatException` on names such as `$name$.txt`.
- `UnityLogger` opened its file without truncating, so a shorter log kept the tail of the previous one; it never unsubscribed, so with domain reload off every Play wrote each message once more and the old subscription hit the closed file; a failing write logged an exception, which it tried to write again, without end. Now a failed write stops the logger first, then reports the error once.

## Unity object extensions *(group C PR)*

### Renamed

| v4 | v5 | Note |
|---|---|---|
| `Corner` | `UnityEngine.TextAnchor` | Same 9 names in the same order, so serialized values keep their meaning (decision 11). |
| `CornerExtensions` | `TextAnchorExtensions` | `GetDirection`, `GetPivot`, `GetRotation`, `IsDiagonal` on `TextAnchor`. |
| `RectTransform.WorldCornerOffset(from, to, percentage)` | `LerpWorldCorners(from, to, t)` | `t` is a fraction in `[0, 1]`, clamped; v4's "percentage" was clamped the same way, so `50` already meant `_To`. |
| `RectTransform.WorldToCanvasPosition(camera, world)`, `Camera.WorldPointToLocalPointInRectangle(canvas, world)` | `RectTransform.TryWorldToLocalPoint(worldCamera, world, canvasCamera, out localPoint)` | One method for every canvas render mode and scale; pass `null` as `canvasCamera` for Screen Space Overlay. Returns false behind the camera. |
| `Camera.CalculateFrustumPoints(distance, midpoints)` → `Vector3[]` | `Camera.GetFrustumPoints(distance, Span<Vector3> points, edgeCenters)` | Fills your span (`stackalloc Vector3[4]` or an array); no allocation. Same order. |
| `Camera.CalculateFrustumPoints(index, distance, midpoints)` | `Camera.GetFrustumPoint(TextAnchor anchor, distance)` | Computes one point; corners, edge centers or the center. Index 0–3 → `LowerLeft`, `UpperLeft`, `UpperRight`, `LowerRight` (edge centers: `MiddleLeft`, `UpperCenter`, `MiddleRight`, `LowerCenter`). |
| `Camera.CalculateFrustumPointsAtHeight(height, midpoints)` | `bool Camera.TryGetFrustumPointsAtHeight(height, Span<Vector3> points, edgeCenters)` | Returns false instead of logging when a ray misses the plane. |
| `Camera.CalculateMouseAngle(world)` | `Camera.ScreenAngleTo(world, Vector2 screenPoint)` | Pass the cursor position yourself; v4 read `Input.mousePosition`, which throws when only the Input System package is active. |
| `Camera.CalculateSize(distance)` | `Camera.GetFrustumSize(distance)` | World-space frustum size (v4's doc wrongly said screen size); computed from the projection matrix. |
| `Transform.GetDistanceToHeight(height)` | `bool Transform.TryGetForwardDistanceToHeight(height, out distance)` | v4 returned a negative distance when looking away and `+Infinity` when level. |
| `Transform.Local(offset, angles, ...)`, `Local(axis, offset, angles, ...)` | `Transform.OffsetPosition(offset, eulerAngles)` | See *Fixed*. Axis form: `OffsetPosition(Vector3.right * d, angles)`. |
| `Selectable.GetNextActive(direction[, out previous])` | `Selectable.FindNextInteractable(direction[, out previous])` | See *Fixed*. |
| `Object.Get<T>()` | `bool Object.TryGet<T>(out T result)` | `T` may be an interface. See *Fixed*. |
| `GameObject/Component.GetComponentsInChildren<T>(includeInactive, excludeSelf, onlyDirectChildren)` → `IEnumerable<T>` | `GetComponentsInChildren<T>(includeInactive, excludeSelf, onlyDirectChildren, List<T> results)` | Fills your list (cleared first), like Unity's own overload. |
| `Material.TryGetInt/TryGetFloat/TryGetColor(..., out value, bool printIfNotFound)` | Same without `printIfNotFound` | Log at the call site if you need it. |

### Removed

| Removed | Use instead |
|---|---|
| `MonoBehaviour.RectTransform()` | `transform as RectTransform`; UI `Graphic`s have `rectTransform`. |
| `Transform.AsRectTransform()` | `transform as RectTransform`. |
| `Transform.EulerAngles()`, `LocalEulerAngles()` (`float3`) | `(float3)transform.eulerAngles`. |
| `Transform.Position2/3()`, `LocalPosition2/3()` (`float2`/`float3`) | `(float3)transform.position`, `((float3)transform.position).xy`. |
| `Transform.Vector2EulerAngles()`, `LocalVector2EulerAngles()`, `Vector2Position()`, `LocalVector2Position()` | `(Vector2)transform.eulerAngles`, `(Vector2)transform.position`, ... |
| `Transform.Local(offset, Operation, ...)`, `Local(axis, offset, Operation, ...)` | `transform.TransformPoint(offset)`. v4 applied the operation to `Vector3.zero`, so it always returned `transform.position` for `Multiply` and `Divide`. |
| `_Visualize` / `_Duration` / `_Radius` debug parameters on camera and transform helpers | `DebugDraw.Sphere(point, ...)` at the call site. |
| `Camera.CalculateFrustumPoints(Vector3 distanceFrom, ...)` overloads | Pass the distance: `Vector3.Dot(point - camera.transform.position, camera.transform.forward)` for the depth of a point. |

### Changed signatures

| v4 | v5 |
|---|---|
| `Camera.CanvasToWorldPosition(canvas, localPosition)` | `CanvasToWorldPosition(canvas, localPosition, distance)`; see *Fixed*. |
| `GameObject/Component.GetComponentInChildren<T>(includeInactive, excludeSelf, onlyDirectChildren = false)` | `onlyDirectChildren` has no default; `T` may be an interface. |
| `ColorOverLifetimeModule.SetColor(index, color)` | Throws `InvalidOperationException` in the color modes (no keys) and `ArgumentOutOfRangeException` for a missing key. |

### Changed behaviour

- Child searches treat a `GameObject` as inactive by `activeInHierarchy`, as Unity's own `GetComponentInChildren` does; v4 used `activeSelf`.
- `AnimatorExtensions.StateNameToHash` throws `InvalidOperationException` in the editor while the `Animator` isn't initialized (inactive): it then reports no layers, so `out layerIndex` would be `-1`.
- `MaterialExtensions.TryGetInt` reads `Integer` properties only. Legacy ShaderLab `Int` properties are stored as floats: read them with `TryGetFloat`.
- `TMPInputFieldExtensions.Deselect` also clears the `EventSystem` selection when the field is selected; otherwise the next Submit input activated it again.
- `Camera.TryGetFrustumPointsAtHeight` casts rays through the view (`ViewportPointToRay`), so it works for orthographic cameras too; v4 cast every ray from the camera position.

### Fixed

- `CalculateFrustumPoints` with midpoints used the already-overwritten first point for the last midpoint.
- `CanvasToWorldPosition` returned the camera position for every input on a perspective camera (viewport z = 0).
- `GetFrustumSize` is correct for physical cameras with any gate fit; the `fieldOfView` × `aspect` formula isn't (verified: gate fit None, Horizontal and Fill give a different width).
- `Transform.Local(offset, angles)` rotated the offset by `angles - localEulerAngles`, so `angles = 0` on a turned object rotated it backwards; it scaled by `localScale`. `OffsetPosition` rotates by `angles` only and scales by `lossyScale`.
- `GetComponentInChildren` with `onlyDirectChildren` skipped the object's own components even with `excludeSelf = false`, and allocated an array per child; `GetComponentsInChildren` with both flags off returned only the object's own components. Lookups use `TryGetComponent`, which avoids the editor's fake-null `GetComponent` result.
- `Object.Get<T>()` returned destroyed objects, threw `MissingReferenceException` on destroyed components and `ArgumentException` for a non-component `T` such as `Material`.
- `Selectable.GetNextActive` never returned when the navigation looped without coming back to the start (A → B → C → B with B and C not interactable); it ignored `CanvasGroup.interactable`.
- `ColorOverLifetimeModule.SetColors/SetColor` threw `NullReferenceException` in the color modes and turned `TwoGradients` and `RandomColor` into a single gradient.
- `StateNameToHash` called `HasState` with layer `-1` before checking the layer (it returns false, so an unknown layer was reported as an unknown state).
- `MaterialExtensions` used `HasProperty`, true for a property of any type, so reading a float property as `int` succeeded with a wrong value.
- `RectTransform.WorldCorner` rents no array any more.

## Components and editor *(group F PR)*

### Renamed and merged

| v4 | v5 |
|---|---|
| `PositionViewer`, `RotationViewer` (+ `PositionViewerEditor`, `RotationViewerEditor`) | `TransformViewer` (+ internal `TransformViewerEditor`). It stores nothing; its editor shows every value read-only. Existing `PositionViewer` components become `TransformViewer` (same script GUID); `RotationViewer` components become *Missing Script*: add a `TransformViewer`. |
| `ElementNamesDrawer` | Merged into `ElementNameDrawer`, which draws both attributes. |
| `CameraHelper.OnAspectRatioChanged` | `CameraHelper.ScreenSizeChanged`. |
| `ChildLabelDrawer` (Odin) | `MomSesImSpcl.Utilities.Odin.Editor.ChildLabelDrawer`; `MomSesImSpcl.Utilities.Editor.ChildLabelDrawer` is the new plain drawer. |

### Removed

| Removed | Use instead |
|---|---|
| `EditorMonoBehaviour` | Unity's built-in `EditorOnly` tag, which strips the `GameObject` from player builds. |
| `CameraHelper.Camera` | `Camera.main` (cached by Unity). |
| `CameraHelper` as a component | It is a static class now: remove the component from the camera's child; the hidden `Canvas` it added is not needed. |
| `Letterbox.borders`, `Letterbox.color`, the bar `Image`s and the required `Canvas` | `Letterbox` goes on the `Camera` and narrows `Camera.rect`; the bars show what is behind the viewport. Delete the old bar images. |
| `IsExternalInit` | The package no longer uses `init`. If your code does, add your own `internal` `System.Runtime.CompilerServices.IsExternalInit`. |

### Changed behaviour

- `EditorComponent` (and `InspectorComment`, `AngleFinder`, `TransformViewer`) are removed from scenes at build time; the runtime `Awake` check stays for objects instantiated at runtime. `DevelopmentMonoBehaviour` still destroys its object in `Awake` in non-development builds (it checks only `Debug.isDebugBuild`, which is true in the editor): Unity's build cache reuses an unchanged scene across Development and non-Development builds, so build-time stripping would be wrong.
- `Letterbox` sets `Camera.rect` and resets it to the full screen when disabled. The maximum aspect ratio is two `int`s, `maxAspectWidth` and `maxAspectHeight` (was a `SerializedTuple<byte>`, so set it again). Screens narrower than the maximum get the full viewport, as before (there were never top and bottom bars).
- `CameraHelper.ScreenSizeChanged` clears its subscribers when Play Mode starts, also without a domain reload: subscribe in `OnEnable`.
- `AngleFinder` measures counter-clockwise from the screen's right, as `Camera.ScreenAngleTo` does; it no longer adds an `InspectorComment`.
- `ProgressBar` is a plain serializable class without Odin, drawn as one bar with the steps and the remaining time. `Value` is clamped to `Max`; `InProgress` is a public property.
- `AsEnumDrawer` draws `[Flags]` enums as a flags field, shows mixed values, and draws a warning instead of throwing for a non-integer field, a non-enum type, or a `[Flags]` enum backed by `long` or `ulong` (Unity's flags field supports enums up to 32 bits).
- `ElementNameDrawer` labels nested collections by the innermost index, keeps the default label outside a collection and past the last name, and gives expanded elements their full height.
- `ChildLabelAttribute` has a plain drawer, so it works without Odin.

### Fixed

- `AngleFinder` passed GUI coordinates (y down) to `ScreenToWorldPoint` (y up), so the target was mirrored about the screen's horizontal center; each `OnEnable` added another `InspectorComment`.
- `ProgressBar` never showed the remaining time.
- `ElementNameDrawer`/`ElementNamesDrawer` drew expanded elements over the next ones, used the outer index in nested collections and used exceptions for control flow on every repaint.
- `AsEnumDrawer` threw on every repaint for unsupported fields.
- `Letterbox` threw `IndexOutOfRangeException` with no bar images and sized the bars in screen pixels inside a scaled canvas.
- The `com.unity.modules.ui` version define is gone: nothing needs it.

## Data types *(group D PR)*

### Replaced

| v4 | v5 | Data |
|---|---|---|
| `SerializedDictionary<K,V>` | `Dictionary<K,V>` with `[SerializeField]`, serialized by Unity 6.6 itself. | Doesn't load by itself; see *Migrating SerializedDictionary data*. |
| `Float4Parameter` | `Optional<Vector4>`: `value` + `hasValue`, `Value` throws when unset, `TryGetValue`, `GetValueOrDefault`, implicit from `T`. Works for any `T`. | Change the field type: v4 data loads (`value` has the former name `vector4`, verified with an asset). The `Vector2`/`Vector3`/`Quaternion` constructors are gone: convert to `Vector4` first. |
| `SerializedTuple<T>` | `SerializedTuple<T1, T2>`: write `SerializedTuple<byte, byte>` for `SerializedTuple<byte>`. Converts to and from `(T1, T2)`. | Change the field type: `item1`/`item2` keep their names. |
| `SelectableEntry<V>`, `SelectableEntries<V>`, `ReadonlySelectableEntry<V>`, `ReadonlySelectableEntries<V>` (Odin only) | `SelectableList<T>`, without Odin: `Add`, `Clear`, `SetSelected`, `SetAllSelected`, `Select(values)`, `Populate(values)` (keeps the selection), `GetSelected(List<T>)`, an indexer of `Entry` (`Selected`, `Value`). `new SelectableList<T>(true)` or `ReadOnly = true` replaces the `Readonly…` types. | Doesn't load: select the entries again. |
| `ArrayPoolSlice<T>` | `PooledArray<T>`: `PooledArray<T>.Rent(length, clearOnReturn)`, `Length` (was `Size`), `IsEmpty` (was `Any()`), `AsSpan()` (was `GetSlice()`; slice the span for `GetSlice(start, length)`), `ref` indexer bounded by `Length`. | — |
| `HDRColor` | `[ColorUsage(true, true)] Color` | — |
| `NullableReferenceType<T>` | `System.Runtime.CompilerServices.StrongBox<T?>` | — |
| Drawers `SerializedTupleDrawer<T>` (Odin), `ReadonlySelectableEntryDrawer` | `TupleLabelsDrawer`, `SelectableListDrawer` (plain `PropertyDrawer`s); new `OptionalDrawer`. The assembly `MomSesImSpcl.Utilities.Odin` is gone. | — |

### Migrating SerializedDictionary data

Unity 6.6 stores a `Dictionary` field as a list of `key`/`value` rows. v4 stored `field: list: [key, value]`, one level deeper, so a `Dictionary` field of the same name loads empty (verified). Copy the data once, in the editor, while the old data is still in your assets:

1. Declare the v4 layout next to your code. Any names work; the field names `list`, `key` and `value` must stay:
   ```csharp
   [Serializable] public sealed class LegacyDictionary<TKey, TValue> { public List<LegacyPair<TKey, TValue>> list = new(); }
   [Serializable] public struct LegacyPair<TKey, TValue> { public TKey key; public TValue value; }
   ```
2. Change the field type and add a legacy field that reads the old data under the old name:
   ```csharp
   [SerializeField] private Dictionary<string, int> prices = new();
   [SerializeField, FormerlySerializedAs("prices")] private LegacyDictionary<string, int> oldPrices = new();
   ```
3. Run an editor script that, for each asset, copies `oldPrices.list` into `prices` (`TryAdd` keeps the first row of a duplicate key, as v4 did), clears `oldPrices.list`, and saves: ScriptableObjects, then prefabs (base and nested prefabs before their variants and instances; call `PrefabUtility.RecordPrefabInstancePropertyModifications` for instances), then scenes. Do it in an editor script, not in `OnAfterDeserialize`. This is the order of Unity's own migration guide.
4. Check the data in the Inspector, then delete `oldPrices` and the legacy types.

`Tests/Editor/DataTests.cs` (`NativeDictionary_MigratesV4Data`) runs these steps on an asset. A custom comparer passed to a v4 constructor was lost on load already; with a native field, create it in `OnAfterDeserialize` from a `[NonSerialized]` copy if you need one.

What Unity 6.6's built-in dictionary doesn't support (per its manual): interface or abstract keys and values (except `UnityEngine.Object` types), enums larger than 32 bits, collection keys other than `string`, a dictionary directly inside another collection, `[SerializeReference]` on the field, editing several objects at once, and search in the Inspector. Prefab overrides are stored by index. Duplicate and `null` keys stay in the Inspector with a warning, and only the first one is used.

The manual names no platform restriction; it is an engine feature for every platform Unity 6.6 builds for. Verified here: assets, `JsonUtility` (`{"prices":[{"key":"sword","value":5}]}`), a WebGL build, and Windows player builds with Mono and IL2CPP (`Dictionary<string, int>`, `<int, Vector3>` and `<string, GameObject>` load from a scene; `JsonUtility` round-trips at runtime).

### Changed

| Type | v4 | v5 |
|---|---|---|
| `ObservableDictionary<K,V>` | `OnItemAdded(K, V)`, `OnItemRemoved(K)`, `OnItemUpdated(K, V)` | `ItemAdded(TKey, TValue)`, `ItemRemoved(TKey, TValue)` (with the removed value), `ItemUpdated(TKey, TValue)` only when the value changes (`EqualityComparer<TValue>.Default`), new `Cleared`. Constructors take a capacity and a comparer. `Keys`, `Values` and `foreach` don't allocate. |
| `InterfaceReference<T>` | `T : any`; field `interfaceReference` | `T : class`; field `target` (v4 assets load through `FormerlySerializedAs`, verified with an asset; `JsonUtility` doesn't read the old name). `Interface` is `null` for a destroyed target. New constructors. |
| `ReferenceType<T>` | Implicit conversion to `T` | Explicit: `(T)reference` or `.Value`. |
| `SerializedKeyValuePair<K,V>` | — | Converts to and from `KeyValuePair` implicitly; `==`, `Equals`, `GetHashCode`, `ToString` like `KeyValuePair`. `KEY`/`VALUE` hold the serialized names. Still used by `WeightedShuffleBag`. |
| `ArrayBackedList<T>` | `IEnumerator<T>` | A struct enumerator that throws when the list changes during `foreach`; also `IReadOnlyList<T>`. |
| `ShuffleBag<T>(success, failure, chance)` | Chance rounded to 1/100 (banker's rounding) | Rounded to `1 / resolution` (new parameter, default 1000) half away from zero; a chance above 0 keeps at least one success and below 1 at least one failure. `NaN` and a resolution below 2 throw. `BinaryDraw` takes the resolution too. Weights are still reduced by their greatest common divisor (0.5 is a bag of 2). |
| `WeightedShuffleBag<T>` | Serialized the remaining draws; deleted outcomes with weight ≤ 0 on load; a new `System.Random` per refill | Serializes only the outcomes: after a load (domain reload, Inspector edit) the next `Draw` starts a new cycle. Outcomes with weight ≤ 0 stay, are never drawn, and log a warning at each refill. Shuffles with `SharedRandom`, or with `Draw(ref Unity.Mathematics.Random)` for a reproducible sequence. `Remove` no longer allocates. |

### Fixed

- `ArrayBackedList` checked indices against the capacity, not `Count`, so it returned or overwrote unused slots; it lost its count when Unity serialized it.
- `ObservableDictionary.Clear` always threw; `Remove(KeyValuePair)` removed the key whatever its value.
- `InterfaceReference` converted to `true` and returned the object after its target was destroyed.
- `SerializedTuple.ToString` threw on a `null` item; `SerializedTuple` and `ReadonlySelectableEntry` had `using UnityEditor;` in runtime code, a compile error in player builds.
- `ShuffleBag` with a chance below 0.005 never succeeded, above 0.995 never failed, and `NaN` passed the range check.
- `WeightedShuffleBag`: adding a row in the Inspector (weight 0) deleted it; Inspector edits weren't applied until the bag was empty.

## Third-party integrations *(group G PR)*

Each integration is its own assembly that compiles only when its plugin is installed. Reference the assembly from your asmdef. Only FMOD installed as a folder needs a scripting define (see below). Integrations that were not brought back are listed in *Removed types*.

| v4 | v5 | Assembly | Compiled when |
|---|---|---|---|
| `RpcTargetExtensions.ExcludeServerAndSender(RpcParams, out ulong[], bool, bool)` (`#if NETCODE`) | `RpcTargetExtensions.NotServerAndSender(in RpcParams)` | `MomSesImSpcl.Utilities.Netcode` | `com.unity.netcode.gameobjects` 2.11.0 or newer is installed |
| `EventReferenceExtensions.PlayOneShot(EventReference, string, float)` and `(EventReference, string[], float[])` (`#if FMOD`) | Same names, now `(…, Vector3 position = default)`; the multi-parameter overload takes `ReadOnlySpan<string>` and `ReadOnlySpan<float>` (arrays convert implicitly) | `MomSesImSpcl.Utilities.FMOD` | FMOD for Unity is installed as the package `com.fmod.fmod-for-unity.v204` (the 2.04 tarball from fmod.com), `com.fmod.fmod-for-unity` or `com.firelight.fmod-for-unity` (2.03 converted to a package), version 2.3.0 or newer; for a folder install in `Assets/Plugins/FMOD`, add `FMOD` to *Player Settings → Scripting Define Symbols* |
| `BankReference` (`#if FMOD`) | `BankReference`, unchanged data; new constructor `(string, bool)` | `MomSesImSpcl.Utilities.FMOD` | as above |

### Changed

- `NotServerAndSender` has no `out ulong[]` and no pool-logging parameters: `RpcTarget.Not` copies the ids, so there is no array to return. It excludes `NetworkManager.ServerClientId` instead of a hard-coded `0`. The result is still a `RpcTargetUse.Temp` target: pass it to the RPC right away, never store or dispose it.

### Not brought back

Group G kept only what the plugins don't do themselves. For the rest:

| v4 | Plugin | Use instead |
|---|---|---|
| `TweenExtensions.OnFinish` | DOTween | `tween.OnKill(action)` or `tween.onKill += action`: with auto-kill (the default) it runs once when the tween completes or is killed. v4 ran the action twice on completion. |
| `TweenExtensions.OnCompleteAdd` | DOTween | `tween.onComplete += action`. |
| `CameraShake`, `LightFlicker` | DOTween | `Camera.DOShakePosition` or Cinemachine Impulse; a looping `Light.DOIntensity` tween. |
| `InputActionEventDataExtensions.HorizontalDirection`/`VerticalDirection` | Rewired | Compare the sign of `GetAxis()` yourself (v4 mapped 0 to Left/Down). |
| `CustomRewiredStandaloneInputModule` and its editor | Rewired | Rewired's `RewiredStandaloneInputModule`; uGUI's automatic navigation already skips non-interactable Selectables. |
| `AsEnum` on a protected integer | The package that defines the type | `((int)protectedValue).AsEnum<T>()`. |
| Protected integers in `AsEnumDrawer` behind a define | The package that defines the type | Back without a define: `[AsEnum]` works on any struct field with `implicit` or `explicit` operators to and from an integer type. |
| `PlatformDetector.Platform.SteamDeck` | Steamworks.NET | `SteamUtils.IsRunningOnSteamHardware() == ESteamHardwareType.k_ESteamHardwareTypeSteamDeck`, after Steam is initialized (Steamworks.NET 2025.165.0 removed `IsSteamRunningOnSteamDeck`). It also works for Windows builds under Proton, which v4's Linux-only check missed. |
| `UniTaskExtensions.GetResult` | UniTask | `await`; or `GetAwaiter().GetResult()` once `Status.IsCompleted()`. `ObjectPoolExtensions.PreloadAsync` returns `Awaitable`: call `.AsUniTask()` on it. |
| `ValueEnumerableExtensions.ToArrayPoolSlice` | ZLinq | ZLinq's `ToArrayPool()`, which returns a disposable `PooledArray<T>`. |
| `VR_BUILD` and `InputSource.VR` | — | `UnityEngine.XR.XRSettings.isDeviceActive`. |
| `RuntimeCodeExecutor` and the bundled Roslyn DLLs | Roslyn | Not supported: it needs Mono and pins Roslyn to 4.13 on Unity 6.6. Use your IDE's immediate window while debugging. |
| `Title`, `RegexTester`, `Rotator`, `Test`, `SerializedSingletonMonoBehaviour<T>` | Odin Inspector | Odin's `[Title]` or Unity's `[Header]`; the rest was test or demo code. |

Odin Inspector adds `ODIN_INSPECTOR` to the Player Settings itself, and the define stays after Odin is removed. `MomSesImSpcl.Utilities.Odin.Editor` then fails to compile: remove `ODIN_INSPECTOR` (and `ODIN_INSPECTOR_3`, …) from *Scripting Define Symbols* together with Odin. The same goes for `FMOD` with a folder install of FMOD.

### Not brought back (FMOD)

| v4 | Use instead |
|---|---|
| Type-keyed `PlayOneShot(EventReference, Type, STOP_MODE, …)` and `Stop` | A `StudioEventEmitter`, or keep your own `EventInstance`. The v4 version leaked the replaced instance and stopped sounds across objects of the same class. |
| `GetEventDescription`, `GetParameterId`, `GetBankName`, `GetName`, `ReleaseIfValid`, `StartIfValid` | `RuntimeManager.GetEventDescription`, `EventInstance.setParameterByName`, `Bank.getPath` + `Path.GetFileName`, the implicit `string` of `PARAMETER_DESCRIPTION.name`, an `isValid()` check. |
| `EventReferenceGuid`, `EventReferenceComparer`, `SerializedGUID`, `SerializedParameterId` | `FMOD.GUID` and `PARAMETER_ID` are serializable themselves; key collections by `EventReference.Guid`. |
| `FMODParameter`, `ParameterLabel` | `ParamRef` on `StudioEventEmitter`, or `setParameterByName` / `setParameterByNameWithLabel`. |
| `FMODHelper` (editor) | FMOD's editor cache: `EventManager.EventFromGUID(guid)` gives an event's `Path`, `Banks` and `Parameters` (with labels). |

### Fixed (FMOD)

- The parameter `PlayOneShot` overloads set no position, so a 3D event played far away and was inaudible.
- Parameter arrays of different lengths made FMOD read past the shorter array; now an `ArgumentException`.
- A parameter looked up before its bank loaded was cached as a zero ID and never set afterwards; parameters are now set by name.
- A missing event threw `EventNotFoundException`; now it logs a warning, like `RuntimeManager.PlayOneShot`.
