# XML doc tags: which one when

Companion to the [documentation rules](documentation.md), which stay binding. Based on Microsoft's [recommended tags](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags). The compiler checks every `cref` and `<param>` name (CS1574, CS1572, CS1573) only with `-doc` in a `csc.rsp`, which Unity's compile does not pass by default; without it a misspelled or renamed one compiles silently.

| Tag | Use when | Notes |
|---|---|---|
| `<summary>` | Every type and member | One or two sentences that stand alone; the hover shows it first. |
| `<param>`, `<typeparam>` | Every parameter, every generic parameter | Name must match; the compiler warns otherwise. |
| `<returns>` | Every return value except `void` and the non-generic `Task`, `ValueTask`, `UniTask`, `Awaitable` | Say what `null` or `false` means. |
| `<paramref>`, `<typeparamref>` | Text names a parameter | Not plain text: tools format it, and rename refactors update it. |
| `<exception cref>` | The member throws on purpose (a contract) | One per exception type, with the condition. Not for bugs. |
| `<see cref>` | Text names a type, member or keyword type | Inline link; the compiler verifies it only with `-doc`. |
| `<see href>` | An external URL | `cref` cannot link URLs. Prefer this over `<a>`. |
| `<seealso cref>` | A related member the text does not mention | Goes to a "See also" list, not inline. |
| `<see langword>` | Text names a C# keyword: `<see langword="null"/>`, `true`, `static`, `async` | Renders as a keyword and links to its language docs in Visual Studio. |
| `<c>` | Code that cannot be linked: locals, numbers, strings, expressions (`<c>count</c>`, `<c>0</c>`) | Code font, so it stands out from prose. `<tt>` is deprecated. |
| `<br/>` | Ending a line inside `<summary>` or `<remarks>` | Hovers merge plain line breaks; put it at the end of the line it ends. |
| `<i>` | A side note or caveat | Renders italic in IDE hovers. |
| `<b>` | A warning, or an event argument label | Renders bold in IDE hovers. |
| `<remarks>` | Details that do not fit the summary: algorithm, threading, lifetime | Shown below the summary (Object Browser, Rider); the summary must not depend on it. |
| `<list type="bullet\|number">` | Steps or options inside `<remarks>` | Each `<item>` holds a `<description>`. |
| `<example>` + `<code>` | Use is easy to get wrong | `<code>` for multi-line code; skip examples that restate the signature. |
| `<value>` | A property's value needs more than its summary (unit, range, default) | Otherwise the summary is enough. |
| `<para>` | A real paragraph break in long `<remarks>` | Double spacing; use `<br/>` for single lines. |

Not used:
- `<inheritdoc/>`: overrides get no comment and the IDE inherits the base docs. It matters only when a generated XML doc file ships (a public package), because that file does not inherit.
- `<include>`: docs live next to the code.
- `<u>`: underline reads as a link.

Write `<` and `>` in text as `&lt;` and `&gt;`.
