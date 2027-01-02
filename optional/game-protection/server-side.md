# Keep logic and data on a server

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Code and data that never reach the player's device cannot be read from it. This is the strongest protection for logic, and the most expensive for players and studio. This page is about what a copier cannot get. Cheating, checks of requests, economy and saves are a different subject and not part of this module.

## Decide

**Move it** when the game is online anyway, the answer may take a network round trip, and the rule or the data behind it is worth hiding.

**Keep it on the device** when the game is offline, when it must react within a frame, or when anybody can work out the rule by playing. A solo game does not get a server for protection alone: the connection becomes a reason for bad reviews, the server costs money for as long as the game is sold, and the game dies with it.

| System | Server fits | What players can still work out |
| :--- | :--- | :--- |
| Loot tables, rewards, progression | Yes; send the result, not the table | Chances, from many observations |
| Matchmaking, anti-fraud rules | Yes, and never explain a refusal in detail | Rough behavior |
| Economy simulation, dynamic prices, market formulas | Good fit: rare updates, small results | Trends; a patient player approximates the formula |
| Procedural generation | When a level is needed only once and may take a moment. Send the result, not the seed, if the seed plus known rules gives it away | The style of the results |
| NPC and customer decisions, behavior trees | Slow, strategic decisions: yes. Movement and reactions: no | Behavior is visible by nature |
| Quests, events, world state | Conditions and future steps stay on the server; send the current step | What was played is documented by fans |
| Proprietary data sets | Yes, with queries that return little | Everything that can be asked for, one query at a time |
| Physics, camera, input, combat feel | No, except in competitive multiplayer, where the server simulates and the client predicts | – |

**Between the two:** the client predicts and shows at once, the server confirms or corrects. The client then needs a simplified rule. Give it only what the display needs, not the full formula.

## Rules when you do it

1. **Send what the player may know now.** Hidden cards, positions behind walls, the next wave and other players' data must not be in the message. Anything sent and hidden by the interface is public. In Netcode for GameObjects `CheckObjectVisibility` decides which client receives an object; Netcode for Entities sends the relevant ghosts only.
2. **Answer only entitled accounts, and only with what this player may see.** An open interface gives the data set away one query at a time. Limit such queries per account; the platform's own limits protect the platform, not your data.
3. **Close the direct way.** Unity Gaming Services allow players to call service endpoints directly by default. Deny what players need not read with access control and answer through Cloud Code.
4. **No server secrets in the game**: no admin token, publisher key, database address with password. Steam's ownership check needs the publisher key and is therefore a call between servers. The game sends the ticket from `GetAuthTicketForWebApi`, your server checks it.
5. **Keep server code out of the client.** A dedicated server build defines `UNITY_SERVER`. Put server logic into its own assembly with the define constraint `UNITY_SERVER || UNITY_EDITOR`, so that host mode and tests still work in the Editor, then search the client build for its class names. If players host the game, see [below](#when-players-host-the-server). `NetworkBehaviour`s, network prefabs and the declarations of remote calls stay the same on both sides; only the plain classes behind them move. The optimization setting for dedicated servers removes assets from the *server*; it does not remove server code from the client.
6. Hosting (GameLift, Agones, PlayFab, Nakama, own machines) does not make a game authoritative. The code does.

## What players learn by asking

A rule that never leaves the server can still be rebuilt from its answers. In an [own trial](content-delivery.md#values-calculated-in-advance) with a price formula of five numbers, 50 prices seen in the game, rounded to whole coins, were enough to rebuild it: half of all 10,100 prices came out within 1 %, in each of five draws. 10 prices were enough for 3 %. This needs a good guess about the kind of formula, and most games use the usual kinds.

What was never shown stayed unknown: rebuilt from 200 prices of the levels 1 to 40 only, the prices above level 100 were typically wrong by a third up to ten times. So the amount and the range of the answers count, not their exactness.

- **Answer the question, nothing else.** The final price, not the base price, the factors and the discount. No chance of success, no score of a rule, no reason for a refusal. Every intermediate value makes the rest easy.
- **Show what is due.** Items, levels and areas that a player has not reached are not in the answer, also not as a locked entry with its values.
- **Let the rule use something players do not see,** such as the stock of the whole world or the sales of the last week, if the game design wants that anyway. Random noise on top only lowers the exactness and annoys players.
- **Limit questions per account** to several times what the busiest honest player needs, and count how many *different* things an account asks for per day. A program that reads a price list asks for everything once; a player asks for the same few things again. Tell nobody automatically that they cheat: look at it first.
- **Mind the other doors:** public web pages and interfaces of the game, the [mod API](modding.md), rankings and replays with all their values. What one of them shows, the server need not hide.
- **The simplified rule for the client's preview** is a gift if it is the real one with other names. Often the last answer of the server plus "about" is enough for the display.

Worth it only for rules that are valuable and that players cannot simply collect on a fan page. Otherwise save the work: fans write down prices and drop chances of every popular game.

## Values and keys from your server

For a game that is online anyway: events, prices, drop tables and the keys of [encrypted content](content-delivery.md#hold-content-back-until-it-is-due) come from your backend on the day they apply. Then no build gives them away early, and you can change them without an update.

- **Send only what applies now.** A list with next month's events is as good as a build with them. Start and end are decided by the clock of the server.
- **These values are not secret once they are sent.** The client uses them for the display; what counts is calculated on the server with its own values.
- **Checked like all foreign data:** [a range for every value and a built-in one as fallback](../../knowledge/coding/outside-data.md#settings-from-a-server-and-downloads).
- **Without a connection** the last valid values go on. The built-in ones are harmless standard values, with nothing unreleased in them.
- **What a player has unlocked stays unlocked,** offline too: store the key or the decrypted content on the device.
- **Rankings and rewards that count online** are given only when the server has confirmed them. Say so in the game while it is offline.
- **An offline game stays offline.** Never add a duty to connect for the sake of this protection.
- **The end of the service:** the last version contains the last values and all keys.

**Check:** record what a new test account receives in one session and search it for unreleased names, later dates and intermediate values. Play once with the server switched off.

## When players host the server

The server program is then in the hands of strangers, like the client. There are two kinds of server, and they are never mixed up:

| | Server program that players run | Backend of the studio |
| :--- | :--- | :--- |
| Who can read and change it | Everybody | Nobody outside the studio |
| Decides | What happens in its own world | Accounts, ownership, official rankings, purchases, everything that counts outside one world |
| Believes | Its own rules, no client | No hosted server: what is earned there stays there |

**Treat the server program like the client.** Everything that protects the game is needed there too: IL2CPP if it has no C# mods, high stripping, no symbols, obfuscation of the valuable assembly, a check of the finished build. A game whose client is hardened and whose server program is not has gained nothing: the same rules are in both.

- **Not in it:** keys of the studio, addresses and commands of your own administration, unreleased content, rules that only your own servers use. Put code for your own servers into an assembly with a define constraint of its own, such as `STUDIO_SERVER`, and build the public program without it. Better still, keep that code in the backend, so that there is nothing to forget.
- **The dedicated server shows more than the client:** loot tables, spawn rules, how cheats are noticed. Decide per system whether it may be read. What must stay secret is answered by your backend, and then a hosted world does not work without it.
- **Hosting from the game's menu** needs the server code in the client. Hosting only with a separate server program does not: then the constraint from rule 5 works, and the client shows less.
- Checks against cheating on a hosted server protect its players from each other. They never bind the host.
- Client and server program come from the same version and the same obfuscation settings. Remove both from the store together.

**Protect the players from the host:**

- No password and no login token that works elsewhere goes to a hosted server. It gets a [ticket for this one server](../../knowledge/coding/accounts-api.md#who-is-calling).
- What the server sends is foreign data for the client: lengths, ranges, file names, links and texts are [checked](../../knowledge/coding/outside-data.md). It never sends code or files that the client runs.
- It learns only what the game needs: a name and an id, no e-mail address, no real name, no list of friends. It always sees the network address of a player who connects directly; a relay hides it.
- Say in the server list that a person outside the studio runs this server.

**Check:** search the finished server program for the names of studio-only classes, internal addresses and unreleased content, for each platform; join with a ticket for another server, an old one and a used one.

**Tested** (Unity 6000.7.1f1, Netcode for GameObjects 3.2.1, Windows x64, IL2CPP and CoreCLR):

- Plain and obfuscated clients played on plain and obfuscated dedicated servers in every combination, with the network classes left out of the obfuscation.
- The server rules were in no client. The unprotected server showed the names of their class and method and the names of the items.
- Obfuscation removed the method name from the server, and the item names only with text encryption. The class name stayed in `globalgamemanagers.assets`: give such a class a neutral name.
- Linux servers were built and searched with the same result, but not run.

*Evidence: [own test](../../research/game-protection/benchmarks/README.md#1-exposure-test-what-do-the-shipped-files-contain), servers that players host.*

## What it costs

| Cost | Question before you start |
| :--- | :--- |
| Delay | Which actions may wait for a round trip, also from another continent? |
| Outage | What can a player still do when the server is away? A grace period or offline mode avoids refunds |
| Running costs | Cost per active player and month, over the years of sale, not only at launch |
| Regions | Where are the players? Several regions multiply cost and work |
| Operation | Who reacts at night? Who updates the server when the client changes? |
| End of service | Prepare a last version that runs without the server, or that players can host. Plan it at the start, since a license or a server-only system may forbid it later |

**Law on the end of service** (state of 2026-12-25): the European Commission answered the citizens' initiative "Stop Destroying Videogames" in June 2026 and, according to the press, proposes no binding law. A California bill that would require an offline version or refunds was pending. Ask a lawyer before you sell a game that needs a server.

**Check:** the client build contains no server class name and no table that belongs on the server; the messages to a test account contain nothing the player should not know; an account without the right gets no answer.
**Undo:** hard. Data formats and accounts depend on it. Try it on one system first.

*Evidence: [findings](../../research/game-protection/findings/server-authority.md) V-F01 to V-F17. Netcode statements come from package manuals of versions 2.7 and 1.9.3. The first table and the cost questions are reasoning.*
