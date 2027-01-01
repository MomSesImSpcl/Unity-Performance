# SEC11: Own test: cheats against a Unity game, and own checks against them

- Retrieved: 2026-12-27 to 2027-01-01; own tests
- Setup: small single-player game of our own (money, health, shop, daily reward, enemies behind walls), Unity 6000.7.1f1, Windows 10 x64 release players, CoreCLR and IL2CPP Master, one PC, offline. Also with Entities 6.7.0 and Netcode for Entities 7.2.0. Two memory tools, two speed tools and small programs of our own, used only against this game.
- Status: done for Windows. The code of the checks is not published. Not tested: kernel cheats, phones, macOS, Linux, Web, consoles. Normal play was a bot, not a person.

## Findings

1. Without protection: money changed by "search the number, write" in 1 to 20 s, a changed plain save loads, speed tools run the game at the set rate, a date set forward gives the daily reward again. The same with `MonoBehaviour` fields and with components on entities.
2. Protected numbers: a write from outside noticed after 0.01 to 0.08 s, the real number unchanged.
3. Sealed save: 0 of 164 copies with one changed bit load. An older save copied back loads.
4. Speed check: x1.05 noticed after about 5 to 6 s, x2 after 2 to 3 s, x5 after about 1 s. The speed is reached all the same.
5. Wall check: six ways to see through walls, 2 to 3 s, once 13.8 s. A program that only reads positions is never noticed.
6. Code check: changed game code (IL2CPP) after about 2 s, changed code of the engine on IL2CPP, CoreCLR and Mono after 1 to 2 s. Neither speed tool changed the engine's code, so this does not replace the speed check.
7. Known tools with the final versions, five attacks three times each: 15 of 15 noticed on IL2CPP and on CoreCLR, money and save unchanged, double speed reached.
8. Normal play on each of both players: 4 x 30 minutes, and 4 x 20 minutes with pauses, slow motion and stutters: no report.
9. Overlays of NVIDIA, Discord and Steam and OBS Game Capture, IL2CPP and CoreCLR, Direct3D 12, runs of seconds to minutes: no report, no changed code in game or engine. Steam and OBS load a DLL into the game, which shows as a weak sign. Direct3D 11, Vulkan and other tools not tested.
10. Nothing inside the game noticed: foreign code that calls the game's own method (only its DLL showed), positions read from outside, an old save, a date set forward without a server, a faked right file hash.
