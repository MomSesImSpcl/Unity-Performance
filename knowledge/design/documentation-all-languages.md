# Code documentation in every language [HARD RULE]

Every source file is documented to the same standard as C# ([documentation](../csharp-rules/documentation.md)), in the language's own doc comment format so editors show it on hover. The project's own convention wins where it has one.

## Same coverage in every language
- Every file starts with a short comment that says what it is for, unless the file holds one documented type of the same name.
- Every function, method, class, type, constant and exported value gets a doc comment, whatever its visibility. Overrides get none unless they change behavior.
- Every parameter, every return value (also when it can be `null`, `undefined` or `None`), every thrown error and every side effect (files written, processes started, globals changed) is documented.
- References to other code use the format's link syntax; other code (locals, numbers, strings) is marked as code.
- Full sentences, third person, ending with a period. Booleans read "True if …, false otherwise."
- Inline comments, hygiene and re-checking docs after a change follow the C# rules: why-only, own line, no commented-out code, banners, journals or bylines.
- Generated files (bundles, `dist/`, minified output) are not edited: document their source.

## Format per language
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
