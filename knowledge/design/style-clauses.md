## §4 Style clauses (the part outside the formatter)

- **[HARD RULE] A formatter is mandatory repo-wide**: `dotnet format` (or IDE + .editorconfig), `gofmt` / `goimports`, `clang-format`, `spotless` / `google-java-format`. Formatting arguments end at the tool's configuration; reviews don't discuss whitespace.
- **[DEFAULT] Initialize at the point of declaration**, and declare variables near their first use. C++ always initializes directly — no bare "declare now, assign later" variables.
- **[DEFAULT] Early return first**: guard clauses return illegal and boundary cases at the top of the function so the main logic never grows an indentation level; delete the `else` that follows a `return`.
- **[DEFAULT] One thing per line**: no comma expressions chaining multiple side effects, no nested ternaries; every step of a fluent chain should be readable and nameable (LINQ / Stream are themselves restricted on hot paths — see [C#/Unity language hard rules](../csharp-rules/csharp-language-rules.md)).
