## §3 Frequent rulings (cite directly in review)

| Anti-example | Ruling | Fix |
|------|-----|-----|
| `float delay = 3;` | Missing unit | `float delaySec = 3f;` or a TimeSpan/Duration type |
| `bool flag`, `int temp` | Information-free | Write the state it actually represents: `bool isReconnecting` |
| `GetPlayer()` creates a player internally | Name doesn't match | `GetOrCreatePlayer()` |
| `Update2()`, `NewUpdate()` | History in the name | Delete the old one, keep a single `Update()` |
| `ProcessData(Data data)` | Doubly information-free | Use the real semantics: `ApplyRewardDrop(RewardDrop drop)` |
| C# `public int hp;` | Casing + encapsulation, both violated | `public int Hp { get; private set; }` or private `_hp` |
| Go package named `myUtils` | camelCase package name + "util" | Split by responsibility into lowercase packages like `retry`, `clock` |
| C++ member `int count` shadowed by a local `count` | Shadowing | Standardize members as `count_`; enable `-Wshadow` |
| Java constant `maxRetry` | Constant in camelCase | `MAX_RETRY`, and move it to the class it semantically belongs to |
| `Player.PlayerScore`, `Player.PlayerTarget` | Redundant: repeats the type name | `Player.Score`, `Player.Target` |
| `enum WeaponTypes`, `enum EWeaponType`, `enum WeaponTypeEnum` | An enum holds one value: singular noun, no prefix or suffix | `enum WeaponType` |
| `[Flags] enum AttackMode` without `None` | A flags enum holds several values: plural, with `None = 0` | `[Flags] enum AttackModes { None = 0, Melee = 1, Ranged = 2 }` |
