# Changelog

## [6.0.0](https://github.com/MomSesImSpcl/Unity-Handbook/compare/utilities-v5.1.2...utilities-v6.0.0) (2027-01-02)


### ⚠ BREAKING CHANGES

* see MIGRATION.md, "Migrating from v5 to v6", for every removed part and its replacement.

### Features

* remove unused parts, add RequestGuard, RateLimit and ModLoader ([#151](https://github.com/MomSesImSpcl/Unity-Handbook/issues/151)) ([d816aba](https://github.com/MomSesImSpcl/Unity-Handbook/commit/d816aba8de33b4777f3ce45e3b81c13249af395d))

## [5.1.2](https://github.com/MomSesImSpcl/Unity-Handbook/compare/utilities-v5.1.1...utilities-v5.1.2) (2027-01-02)


### Bug Fixes

* seeded bags, ignored list rows, lost elements and other faults from the review ([#146](https://github.com/MomSesImSpcl/Unity-Handbook/issues/146)) ([405aaef](https://github.com/MomSesImSpcl/Unity-Handbook/commit/405aaef01b0bdb41815f7f247eda1b03de88eebe))

## [5.1.1](https://github.com/MomSesImSpcl/Unity-Handbook/compare/utilities-v5.1.0...utilities-v5.1.1) (2027-01-02)


### Bug Fixes

* show EditorTooltip and EditorHeader in Odin Inspector like Unity's own ([#138](https://github.com/MomSesImSpcl/Unity-Handbook/issues/138)) ([842f7a3](https://github.com/MomSesImSpcl/Unity-Handbook/commit/842f7a38de2e0b988317cb6b1403edba1c544ca9))

## [5.1.0](https://github.com/MomSesImSpcl/Unity-Handbook/compare/utilities-v5.0.1...utilities-v5.1.0) (2027-01-01)


### Features

* add EditorTooltip and EditorHeader, whose texts never reach a build ([#135](https://github.com/MomSesImSpcl/Unity-Handbook/issues/135)) ([d3bb30b](https://github.com/MomSesImSpcl/Unity-Handbook/commit/d3bb30bea3c8941ebd9c8c058163ff34416667f9))

## [5.0.1] - 2026-12-08

### Fixed

- `Get3DLookAtRotation` and `Get2DLookAtRotation` return the default rotation for points closer than `Vector3.kEpsilon`; before, the 3D version logged "Look rotation viewing vector is zero" and returned identity, and the 2D version returned the angle of rounding noise.
- `Median` of `float` and `double` returns an infinite middle value instead of NaN.
- `WeightedShuffleBag` warns about weight-0 outcomes once when it loads, instead of on every refill.
- `ExtractAfter`, `ExtractBefore` and `ExtractBetween` use .NET's regex cache instead of building a `Regex` per call.
- `ICollection.Populate` no longer sets a `List`'s capacity to the exact size, so repeated calls stay amortized O(1) per element.

### Changed

- The docs of the `Damp` overloads for vectors, `Quaternion` and `Color` say they never snap to the target.

## [5.0.0] - 2026-12-06

v5 is a breaking rebuild. [MIGRATION.md](MIGRATION.md) lists every removed, renamed and changed API, with the upgrade steps in its *Summary*.

### Changed

- The library is now the UPM package `com.momsesimspcl.utilities`, installed from its git URL instead of a `.unitypackage`. It requires Unity 6000.6 or newer and only `com.unity.mathematics`.
- The main assemblies are `MomSesImSpcl.Utilities` and `MomSesImSpcl.Utilities.Editor`, with the namespaces of the same names.
- Hand-set scripting defines are gone, except `FMOD` for a folder install of FMOD. Code for optional Unity packages compiles when the package is installed.
- Each area was reviewed and modernized: helpers the platform already has were removed, and names, signatures and behaviour were cleaned up. Many bugs were fixed along the way.

### Added

- `MomSesImSpcl.Utilities.Netcode`: Netcode for GameObjects 2.11.0+ integration (`RpcTarget.NotServerAndSender`).
- `MomSesImSpcl.Utilities.FMOD`: FMOD for Unity 2.03+ integration (`EventReference.PlayOneShot` with parameters, `BankReference`). FMOD installed as a folder in `Assets` needs the `FMOD` scripting define.
- `[AsEnum]` works on fields of any struct that converts to and from an integer.
- Tests for the runtime, editor and integration code.

### Removed

- Wrappers around third-party plugins that were not brought back (DOTween, Rewired, Steamworks.NET, UniTask, ZLinq and others). MIGRATION.md names what to use instead.
