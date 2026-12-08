## Namespaces, types, events and where the e-book differs

Source: Unity's C# style guide e-book (Unity 6). Plugin rules win; plugin naming: [casing](../design/casing.md), [semantic naming](../design/semantic-naming.md).

### Namespaces and files
- PascalCase, no special symbols or underscores; sub-namespaces with dots (`MyApplication.GameFlow`, `.AI`, `.UI`); the e-book says they may mirror the folder structure.
- Namespaces avoid clashes with other code and Asset Store packages. Add a `using` instead of typing prefixes; two same-named classes from different namespaces are written with the prefix.
- A MonoBehaviour's file name matches its class. Other types may share the file, but only one MonoBehaviour per file.
- Interface: `I` plus an adjective for the ability (`IKillable`, `IDamageable<T>`).
- Class names are nouns; methods start with a verb; variable names are nouns (bools excepted); Hungarian notation is not common in Unity.
- Names must be easy to pronounce and search for. The e-book adds that this also gives AI coding tools more context.

### Events
- Event names are verb phrases: present participle for before (`OpeningDoor`), past for after (`DoorOpened`). The plugin's event is a past-tense fact ([semantic naming](../design/semantic-naming.md) rule 10).
- `System.Action` covers most gameplay events (0 to 16 parameters, void return), and saves code.
- Custom event data: a new `EventArgs` type only when needed (e-book example: a read-only struct).

### Differences from this plugin (the plugin wins)
| Topic | E-book | Plugin |
|---|---|---|
| Namespace vs folder | may mirror the folders | mirrors the folders; a package may opt out to one namespace per assembly ([casing](../design/casing.md)) |
| Private field | `m_` prefix (`m_isDead`); `_camel` or `this.` also accepted | `_camelCase`, project may use `m_` |
| Constant | `k_PascalCase` | PascalCase or UPPER_SNAKE |
| Static field | `s_` prefix | no static prefix in the [casing](../design/casing.md) table |
| Public field | PascalCase public fields | a public mutable field is a violation |
| Raising method | `On` + event (`OnDoorOpened()` calls `DoorOpened?.Invoke()`) | `On` + event is the handler; the raiser is an imperative action |
| Handler | `Subject_Event`, e.g. `GameEvents_DoorOpened` | `On` + event |
| Delegate | `Action` or `EventHandler<T>`; EventArgs may derive from `System.EventArgs`; team picks | `event Action` / `Action<T>` ([event patterns](../design/patterns-state-command.md)) |

Sources: https://unity.com/resources/c-sharp-style-guide-unity-6 (p11-22)
