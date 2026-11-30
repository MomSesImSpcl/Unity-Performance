## Data and types

- Structs over 16 B are passed with `in`; `readonly struct` is the default form [DEFAULT]. Never use mutable structs as dictionary values or return them from properties.
- Hot calls on struct implementations use a generic constraint (`where T : IEffect`), not an interface-typed parameter (that boxes). Mark classes `sealed` when not designed for inheritance; avoid virtual or interface calls in inner loops.
- `throw` never on hot paths; expected failures return `bool TryXxx(out ...)` [DEFAULT]. Properties do O(1), side-effect-free reads only; anything heavier is a method (`Load…`, `Calc…`) [DEFAULT].
