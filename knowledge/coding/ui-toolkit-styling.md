# UI Toolkit styling: USS selectors, classes, themes, transitions, keyframes, naming (BEM)

## Selectors

- Avoid broad selectors: anything ending in the universal selector `*`, or generic Unity classes such as `.unity-button` (restyles every default button).
- Avoid deep descendant selectors (`#menu Label`) that walk large parts of the tree; prefer the child combinator `#menu > .menu__label` or a dedicated class.
- Precedence, highest first: inline style, `#name`, `.class`, C# type. On a tie, the later rule in the USS file wins. A selector with no effect usually loses to an inline override.

## Classes, not inline styles

- Shared look lives in USS selectors; inline values only for one-off exceptions (a unique icon). In UI Builder, turn overrides into selectors with **Extract Inlined Style to Selector** (or **Add Style Class to List** for all of them).
- Change state from code by swapping classes (`AddToClassList`, `RemoveFromClassList`, `EnableInClassList`). Built-in states (`:hover`, `:focus`, `:active`) are pseudo-classes and need no code; custom states need classes. Inline beats every selector, so a style written inline makes later class changes stop working.
- Repeated values (colors, sizes, asset references): USS variables.
- Themes: a TSS file inheriting the Unity Default Runtime Theme (or your base theme) that overrides only the selectors that differ; missing ones fall back to the parent. Assign it as the Panel Settings **Theme Style Sheet**. In 6.7 theme sheets and the USS files they import win over Unity's built-in styles whatever the specificity.

## Transitions instead of coroutines

Animate state changes with USS transitions (property, duration > 0, easing, delay) triggered by a class or pseudo-class change, not with coroutines writing styles. Sequence follow-up work from `TransitionEndEvent`, and handle `TransitionCancelEvent` too, so a canceled transition doesn't stall the sequence. Which properties animate cheaply, and per-frame animation on large hierarchies: [move, fade and animate](ui-toolkit.md#move-fade-and-animate).

Keyframes (6.7): an Animator on the Panel Renderer's GameObject plays `AnimationClip`s that target elements, or USS assigns a `UIAnimationClip` with `animation-name` (no blending: the last applied wins). A running clip owns its properties, so transitions on them do nothing; keyframe `translate`, not `top`. What an Animator driving UI Toolkit costs per frame is undocumented.

## Gradients, gaps and draw order (6.7)

- **New USS** (6.7): `linear-gradient()`/`radial-gradient()` backgrounds (up to four stops) instead of gradient images; `gap` instead of per-child margins; `z-index` reorders drawing and picking without layout (batching effect undocumented). Grid layout and `-unity-curvature` are experimental.

## Naming (BEM)

- Classes and element names: kebab-case `block__element--modifier`, e.g. `navbar-menu__shop-button--small`. Omit the block for generic parts (`button--small`).
- Children created in a control's constructor get block-scoped classes (`my-block__first-child`).
- Name roles, not types: `inventory__slot--equipped`, not `inventory__button--equipped`; no `Button`/`Label` type or `#name` in BEM selectors.
- Semantic modifiers: `button--quit`, not `button--red`.
- Prefix the classes of controls shared across projects or libraries to avoid clashes.
- Use the same names in UXML, USS, `Q<T>("name")` queries and the UI's art assets.
