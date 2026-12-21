## Documentation [HARD RULE]

These rules fix coverage and styling; what each comment says is up to you. Which tag to use when: [XML doc tags](xml-doc-tags.md).

- Every type and member gets a `/// <summary>`, whatever its visibility: fields, properties, events, methods, constructors, nested types. Serialized inspector fields use `[Tooltip("…")]` instead.
- Overrides and interface implementations get no comment (they inherit the base docs), unless they add or change behavior; then document only what differs. This fits Unity's default compile, which has no `-doc`: with `-doc` in a `csc.rsp` each undocumented public override or implementation raises CS1591, so document it or suppress CS1591.
- Every parameter gets `<param>`. Every return value except `void` and the non-generic `Task`, `ValueTask`, `UniTask` and `Awaitable` gets `<returns>`, including when it is `null`.
- Every mention of a type, member or keyword type uses `<see cref="…"/>`: `<see cref="Player"/>`, `<see cref="Player.Id"/>`, `<see cref="StartMatch"/>`, `<see cref="int"/>`. C# keywords use `<see langword="…"/>`: `<see langword="true"/>`, `<see langword="null"/>`. Other code that cannot be linked (locals, numbers, strings, expressions) uses `<c>…</c>`: `<c>count</c>`, `<c>0</c>`.
- A property that only exposes a field has the summary `<see cref="field"/>.`
- Multiple lines are separated by `<br/>`; side notes and caveats go in `<i>…</i>`; warnings go in `<b>…</b>`. Why: IDE hover tooltips (Rider, Visual Studio) join plain line breaks into one paragraph, so `<br/>` is the only way to keep lines apart; `<i>` and `<b>` render as italic and bold there, so a reader sees at a glance what is a side note and what is a warning. Put `<br/>` at the end of the line it ends, as in the example below.
- Events say when they fire, with a cref to the firing method; each event argument gets its own line: `<b><see cref="int"/>:</b> …`.
- Booleans read "True if …, false otherwise."
- Full sentences, third person, ending with a period. Tooltips follow the same rules, without XML tags.
- Inline `//` comments only for the why: a required order, an edge case, the reason for an `#if`. TODOs are `// TODO: …`.
- Comment hygiene: a `//` comment sits on its own line above the code, not at the end of a code line. No commented-out code, no banners of asterisks or other characters, no change journals, no bylines (`// added by …`): git holds history and authorship. Delete a TODO once it is done or no longer planned.
- After any change, re-read the docs of everything you changed and of every comment that references it (crefs, tooltips, inline comments); fix any that are no longer accurate.

```csharp
/// <summary>
/// Fired at the end of <see cref="StartMatch"/>, after every <see cref="Player"/> has drawn their hand. <br/>
/// <i>Also fired on restart.</i>
/// </summary>
internal static event Action MatchStarted;
/// <summary>
/// Fired when a turn starts. <br/>
/// <b><see cref="int"/>:</b> The <see cref="Player.Id"/> of the <see cref="Player"/> whose turn it is.
/// </summary>
internal static event Action<int> TurnStarted;
```
