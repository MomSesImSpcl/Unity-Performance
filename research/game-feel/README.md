# Game feel research

Evidence behind `knowledge/game-feel` and `knowledge/game-feel-recipes`. Target: Unity 6.7 (6000.7). Hooks and skills never load this folder.

- [Sources](sources.md): what was read, how far, and what was checked against the original.
- [Coverage](coverage.md): which finding stands behind which page, what was checked and what nobody has checked.
- [Claims against research](findings/GF-A00.md): what is often said about game feel, and what studies support.
- `findings/`: one file per source or group of sources. `GF-T` talks, `GF-B` books, `GF-A` studies, `GF-D` developers, `GF-X` accessibility and own tests, `GF-U` Unity 6.7 documentation and package source.

## How sure the pages are

- **[study]** marks a result measured with players. Most studies tested one game with short sessions; many could be read only as an abstract, and the finding says so.
- **[engine]** marks behavior documented for Unity 6000.7 or read in the source of the package version that comes with it.
- **[start]** marks a value to begin tuning from. No study gives right values for screen shake, hit stop, coyote time, jump buffer, cancel windows, number of sound variants, reveal length or gamepad vibration.
- Numbers from shipped games are values of that game, read mostly through a summarising fetch.

## Checks

- `node scripts/check-game-feel-activation.cjs` checks that ordinary requests lead to the pages and that internal work does not. Its requests were written before the pages. It checks what is offered, not whether an agent follows it.
