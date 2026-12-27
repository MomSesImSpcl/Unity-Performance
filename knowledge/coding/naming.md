# Naming mistakes in C#: anti-examples, rulings and fixes

Examples for reviewing or renaming names. The rules, the casing table and the rulings on enums and repeated type names: [names](new-class.md#names), [what names say](new-class.md#what-names-say). Go, C++ and Java: [other languages](other-languages-style.md#frequent-naming-mistakes-in-go-c-and-java).

| Anti-example | Ruling | Fix |
|------|-----|-----|
| `float delay = 3;` | Missing unit | `float delaySec = 3f;` or a TimeSpan/Duration type |
| `bool flag`, `int temp` | Information-free | Write the state it actually represents: `bool isReconnecting` |
| `GetPlayer()` creates a player internally | Name doesn't match | `GetOrCreatePlayer()` |
| `Update2()`, `NewUpdate()` | History in the name | Delete the old one, keep a single `Update()` |
| `ProcessData(Data data)` | Doubly information-free | Use the real semantics: `ApplyRewardDrop(RewardDrop drop)` |
| C# `public int hp;` | Casing + encapsulation, both violated | `public int Hp { get; private set; }` or private `_hp` |
