### Object creation

| Situation | Pattern | Discipline |
|------|------|------|
| High-frequency creation/destruction (bullets, effects, messages, request contexts) | **Object pool** | The default for game clients and high-QPS servers; pools must have a cap and leak detection; for the unified C# pool-family entry point see csharp-zero-gc patterns §1 |
| Complex creation (multi-step, dependency resolution, assembly from config) | **Factory / Builder** | Only when the creation logic itself is worth encapsulating; a `PlayerFactory.Create()` that merely wraps `new Player()` and does nothing else should be deleted |
| Many similar read-only objects (config rows, atlas frames) | **Flyweight** | Share the immutable part, externalize the mutable part; fundamentally a space optimization, see algorithm §3 |
| Constructors with many optional parameters | **Builder or named arguments** | In C#/Java use a Builder at ≥5 parameters or when there are mutually exclusive groups; the produced object must be immutable (eliminating temporal coupling, see cohesion §2.6) |
