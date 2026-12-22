## Formatting, declarations and properties [DEFAULT]

Source: Unity's C# style guide e-book (Unity 6). It is a team starting point; the project's own convention and the plugin's rules win ([precedence](precedence-and-applicability.md), [style clauses](../design/style-clauses.md)). Its naming differences are listed in [naming, namespaces and events](naming-namespaces-events.md).

### Layout
- Choose one indentation (two or four spaces) and one brace style (Allman or K&R); share it in an `.editorconfig`, which beats personal IDE settings and works across IDEs and version control.
- Keep braces on every `if`, `for`, `while`, also single-line and nested bodies, so later edits can add lines safely.
- Spacing: one space after commas and around comparison operators; one before flow-control parentheses (`while (x == y)`); none between a method name and `(`, inside `( )` or inside `[ ]`.
- Pick a line width (80-120 characters) and break long lines into smaller statements.
- No column alignment of types and names, unless it helps (bit flags, data-heavy structs); it costs upkeep and auto-formatters may move it.
- Vertical spacing: keep related methods together; two blank lines may separate fields from methods, or types; keep such spacing to a minimum.
- `switch`: indent cases under the switch and add a `default`, even when all values are covered; the plugin's `default` logs or throws ([lifecycle](write-lifecycle.md)).

### Declarations
- One variable declaration per line.
- Drop redundant initializers: fields start as `0`, `false` or `null`.
- Access modifiers: be consistent about writing or omitting the implicit `private`. Microsoft recommends writing it; the e-book accepts omitting it if it does not hurt readability. A later subclass needs `protected`.
- `var`: the e-book allows it when the type is clear from context, and notes that in `foreach` it always matches the enumerator's type, while an explicit mismatched type may compile and fail at runtime. Plugin rule: `var` only when the right-hand side names the type ([style clauses](../design/style-clauses.md)).
- Avoid special characters (backslashes, symbols, Unicode) in identifiers, although C# allows them: some Unity command-line tools break. No jokes or puns in names.

### Properties
- A read-only value that returns a backing field is an expression-bodied property (`public int MaxHealth => _maxHealth;`); otherwise use `{ get; set; }` with a private setter where writes must stay inside. A computed `=>` body (`FullName => First + " " + Last`) is a getter that re-runs on every read and here allocates a string each time: if its inputs never change after construction, assign it once to a `{ get; }` property in the constructor; with mutable inputs, cache with explicit invalidation or keep it off per-frame reads.
- A simple get or set is a property; complex logic or computation is a method (see also [data and types](write-data-types.md)).

Sources: https://unity.com/resources/c-sharp-style-guide-unity-6 (p11, p13-16, p24-25, p27-34)
