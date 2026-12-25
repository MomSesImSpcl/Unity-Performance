# JavaScript, Python, C++, Go, Java, Lua, shell, shaders: names, doc comments, formatting

For every source file that is not C#. C# files: [new class](new-class.md). The [hard rules](new-class.md#hard-rules-for-every-class) and the [dependency rules](systems.md#dependencies-who-may-reference-whom) apply in every language. Hard rules per language: [other languages](../other-languages/INDEX.md).

## Code documentation in every language [HARD RULE]

Every source file is documented to the same standard as C# ([documentation](new-class.md#documentation-hard-rule)), in the language's own doc comment format so editors show it on hover. The project's own convention wins where it has one.

- Every file starts with a short comment that says what it is for, unless the file holds one documented type of the same name.
- Every function, method, class, type, constant and exported value gets a doc comment, whatever its visibility. Overrides get none unless they change behavior.
- Every parameter, every return value (also when it can be `null`, `undefined` or `None`), every thrown error and every side effect (files written, processes started, globals changed) is documented.
- References to other code use the format's link syntax; other code (locals, numbers, strings) is marked as code.
- Full sentences, third person, ending with a period. Booleans read "True if …, false otherwise."
- Inline comments, hygiene and re-checking docs after a change follow the C# rules: why-only, own line, no commented-out code, banners, journals or bylines.
- Generated files (bundles, `dist/`, minified output) are not edited: document their source.

### Doc comment format per language

| Language | Format | Parameters / return / errors | Link | Code |
|---|---|---|---|---|
| JavaScript, TypeScript, `.jslib` | JSDoc `/** … */` | `@param {type} name`, `@returns {type}`, `@throws {Error}` (TypeScript: types from the signature) | `{@link name}` | backticks |
| Python | PEP 257 docstring `"""…"""` | `Args:`, `Returns:`, `Raises:` sections | `` `name` `` | backticks |
| C, C++ | Doxygen `///` or `/** … */` | `@param`, `@return`, `@throws` | `@ref name` | `@c word` |
| Go | `// Name …` comment above the declaration | in the sentence | `[Name]` | indented line |
| Java, Kotlin | Javadoc / KDoc `/** … */` | `@param`, `@return`, `@throws` | `{@link Name}` / `[Name]` | `{@code x}` / backticks |
| Lua | LuaLS `---` annotations | `---@param name type`, `---@return type` | `` `name` `` | backticks |
| PowerShell | comment-based help `<# … #>` | `.PARAMETER`, `.OUTPUTS`, `.NOTES` | `.LINK` | backticks |
| Shell | `#` block above the function | `Arguments:`, `Outputs:`, `Returns:` lines | name in backticks | backticks |
| HLSL, shaders | `//` block above the function or pass | one line per input and output, with units and space (world, view, UV) | name | name |

Side notes and warnings: start the line with `Note:` or `Warning:` where the format has no italic or bold.

```js
/**
 * Loads the helper index for a project and rebuilds stale files. Writes `Library/UnityPerfIndex/index.json`.
 * @param {string} root The project root.
 * @returns {Promise<Index>} The up-to-date index.
 * @throws {Error} When the root is not a Unity project.
 */
```

## Names in Go, C++ and Java

PascalCase = `PlayerState`, camelCase = `playerState`, UPPER_SNAKE = `MAX_RETRY`. What names say (units, booleans, honest verbs, no `Manager` or `Util`) applies in every language: [what names say](new-class.md#what-names-say). Lua: [Lua naming](../other-languages/lua-naming.md).

| Element | Go | C++ [DEFAULT] | Java |
|------|-----|------|------|
| Types (class/struct/enum/interface) | PascalCase (exported) / camelCase (package-private); interfaces idiomatically end in `-er` (`Reader`) | PascalCase | PascalCase; no interface prefix |
| Methods / functions | PascalCase (exported) / camelCase (package-private) | camelCase (members and free functions alike) | camelCase |
| Locals / parameters | camelCase; very short in short scopes (`i`, `ok`, `ctx`) | camelCase | camelCase |
| Private fields | camelCase | `_` suffix or `m` prefix — pick one per project | camelCase |
| Public fields / properties | PascalCase (exported means public) | camelCase; encapsulate rather than expose | camelCase + getter/setter |
| Constants | Pascal/camelCase (Go doesn't use UPPER_SNAKE) | `kMaxRetry` (k prefix) or UPPER_SNAKE, per project | UPPER_SNAKE |
| Enum members | Type prefix + PascalCase (`ColorRed`), or an iota group | `kPascal` or UPPER_SNAKE | UPPER_SNAKE |
| Generic parameters | Lowercase word or single letter (1.18+) | `T` / semantic PascalCase | Single uppercase letter (`T`, `K`, `V`) |
| File names | all-lowercase snake (`rate_limit.go`) | Per project (lowercase snake is common) | PascalCase = the public class name |
| Packages / namespaces / modules | **All-lowercase single word; no underscores, no camelCase** (`ratelimit`) | Lowercase namespaces | All-lowercase, dot-separated |
| Macros (C++ only) | — | UPPER_SNAKE, and avoid macros where possible | — |

**[HARD RULE] Within one repository, one element gets exactly one spelling.** The table is the default absent a project convention; where the project already has one (especially for C++ and Unity serialized fields), the project governs — but it must be consistent repo-wide.

### Frequent naming mistakes in Go, C++ and Java

| Anti-example | Ruling | Fix |
|------|-----|-----|
| Go package named `myUtils` | camelCase package name + "util" | Split by responsibility into lowercase packages like `retry`, `clock` |
| C++ member `int count` shadowed by a local `count` | Shadowing | Standardize members as `count_`; enable `-Wshadow` |
| Java constant `maxRetry` | Constant in camelCase | `MAX_RETRY`, and move it to the class it semantically belongs to |

## Formatting

- A formatter is mandatory repo-wide [HARD RULE]; the tool per language: [formatter](project-conventions.md#formatter-and-layout).
- [DEFAULT] C++ always initializes directly — no bare "declare now, assign later" variables.
- Early return, no hidden side effects, no flag parameters, one thing per line: [methods](new-class.md#methods).
