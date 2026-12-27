### §1.1 Lua quick reference (game scripting / hot-update contexts, [DEFAULT] camel family)

Lua has no mandated community casing standard (the standard library is all-lowercase; open-source libraries mostly use snake_case), but game teams generally use the camel family to align with the host C#. Absent a project convention, follow this table:

| Element | Spelling | Example |
|------|------|------|
| "Class" / module table | PascalCase, file name == module name | `BattleUnit.lua` → `local BattleUnit = {}` |
| Module functions / methods | camelCase; public methods defined with `:`, statics with `.` | `function BattleUnit:takeDamage(dmg)` |
| Locals / parameters | camelCase | `local hpCurrent` |
| Private convention | `_` prefix (Lua has no real privacy; the prefix is the contract, and external access is rejected) | `self._stateMap` |
| Constants | UPPER_SNAKE, gathered at the top of the module or in a Const table | `local MAX_RETRY = 3` |
| Globals | **No new globals.** Genuinely needed global entry points are whitelisted and PascalCase; everything else is `local` | See [Lua hard rules](lua.md) |
| Event / protocol names | Identical to the C# and server-side literals; don't restyle | Cross-language symbols follow the defining side |

- **[HARD RULE] Before adding a per-file header that `local`izes the library functions you use** (`local ipairs = ipairs`, etc., per project custom), check whether the project already has a shared header template — if it does, use it.
- All the [semantic naming rules](../coding/new-class.md#what-names-say) (boolean and function semantics, units in names, no information-free words) apply equally to Lua.
