# Naming and style: five-language casing quick reference

The only purpose of a name is to **let the reader know what it is, in what unit, and in which direction, without clicking into the definition**. Format (casing) is settled once by the table below; all remaining effort goes into semantics.

## §1 Four-language casing quick reference

PascalCase = `PlayerState`, camelCase = `playerState`, UPPER_SNAKE = `MAX_RETRY`.

| Element | C# | Go | C++ [DEFAULT] | Java |
|------|-----|-----|------|------|
| Types (class/struct/enum/interface) | PascalCase; interfaces prefixed `I` (`IDamageable`) | PascalCase (exported) / camelCase (package-private); interfaces idiomatically end in `-er` (`Reader`) | PascalCase | PascalCase; no interface prefix |
| Methods / functions | PascalCase | PascalCase (exported) / camelCase (package-private) | camelCase (members and free functions alike) | camelCase |
| Locals / parameters | camelCase | camelCase; very short in short scopes (`i`, `ok`, `ctx`) | camelCase | camelCase |
| Private fields | `_` + camelCase (`_hpCurrent`); Unity serialized fields commonly use `m_` or bare camelCase — follow the project | camelCase | `_` suffix or `m` prefix — pick one per project | camelCase |
| Public fields / properties | PascalCase (properties); a public mutable field is itself a violation, see cohesion | PascalCase (exported means public) | camelCase; encapsulate rather than expose | camelCase + getter/setter |
| Constants | PascalCase (`MaxRetryCount`), or UPPER_SNAKE per project | Pascal/camelCase (Go doesn't use UPPER_SNAKE) | `kMaxRetry` (k prefix) or UPPER_SNAKE, per project | UPPER_SNAKE |
| Enum members | PascalCase | Type prefix + PascalCase (`ColorRed`), or an iota group | `kPascal` or UPPER_SNAKE | UPPER_SNAKE |
| Generic parameters | `T`, or `T` + a semantic name (`TState`) | Lowercase word or single letter (1.18+) | `T` / semantic PascalCase | Single uppercase letter (`T`, `K`, `V`) |
| File names | PascalCase = the primary type's name, one primary type per file | all-lowercase snake (`rate_limit.go`) | Per project (lowercase snake is common) | PascalCase = the public class name |
| Packages / namespaces / modules | PascalCase namespaces that mirror the folder path under the assembly root (`Company.Product.Gameplay.Store` in `Gameplay/Store/`); a package may opt out to one namespace per assembly, stated in its own docs | **All-lowercase single word; no underscores, no camelCase** (`ratelimit`) | Lowercase namespaces | All-lowercase, dot-separated |
| Macros (C++ only) | — | — | UPPER_SNAKE, and avoid macros where possible | — |

**[HARD RULE] Within one repository, one element gets exactly one spelling.** The table is the default absent a project convention; where the project already has one (especially for C++ and Unity serialized fields), the project governs — but it must be consistent repo-wide.
