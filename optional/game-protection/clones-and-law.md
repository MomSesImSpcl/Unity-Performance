# Finding clones, keeping evidence, acting on them

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Not legal advice. Law differs by country; each statement here names its own. **A lawyer is needed** before you sue, answer a counter notice, send a notice in a doubtful case, sign or rely on a confidentiality contract, or register rights in several countries.

## What the law covers

| Right | Covers in a game | Does not cover | Region of the source |
| :--- | :--- | :--- | :--- |
| Copyright | Code, art, music, texts, characters, the concrete audiovisual design | Idea, genre, rules, methods of play, names | US: 17 USC 102(b), US Copyright Office. EU: Directive 2009/24/EC for programs |
| Trademark | Name and logo, for the goods they are registered for | How the game plays | Registration not researched here |
| Trade secret | Unpublished code, data, plans, as long as you take reasonable steps to keep them secret | What a player can see or lawfully study in the released game | EU: Directive 2016/943. US: 18 USC 1839 |
| Contract (NDA) | What the partner promised | Third parties | Depends on contract and country |
| Patent | Technical inventions | Game rules as such, in Europe | European Patent Convention, Art. 52 |
| Unfair competition | Copies that mislead about their origin or exploit a reputation | Imitation as such | Germany: UWG section 4 no. 3, narrow |
| Store rules | Impersonation, copied listings, spam | Similar games in general | The store's own policy, worldwide |

**What follows:**

- A game with the same rules, own code and own art is usually legal. The EU court said the same about programs: rebuilding functions in own code does not infringe the copyright in the program (C-406/10).
- A game that takes over many concrete design choices can go too far. US courts let such claims proceed (*Spry Fox v. Lolapps*) or granted them (*Tetris v. Xio*, both 2012). These are single district courts.
- In the EU you cannot forbid lawful users to observe, study and test how your program works (Directive 2009/24/EC, Art. 5(3)). Decompiling is a separate matter with its own conditions (Art. 6).
- **AI-made content:** the US Copyright Office says that prompts alone do not make a person the author. Keep sketches, layers and edits that show human work, or others may be free to copy the picture.
- **Secrets need care to stay secrets.** Access limits and contracts are part of the legal protection. Contracts with US staff should contain the notice of 18 USC 1833(b).

## Prepare before release

1. **Archive per release**: source revision, layered art, audio projects, build files, symbols, store page, trailer, with a list of hashes. Read-only, second place.
2. **Date it independently**: git dates can be changed. A qualified electronic time stamp has a legal presumption of correct date in the EU (Regulation 910/2014, Art. 41).
3. **Own what you use**: written transfer of rights from every contractor, licenses of all bought assets, notes on AI use. Without it you may not own what you want to defend.
4. **Register** where it pays. US: a registration is needed before a lawsuit over a US work; statutory damages and lawyer's fees need it within three months of the first publication or before the copying starts.
5. **Name**: check it, then register the trademark in your main markets with professional help.
6. Record when and where you showed each distinctive element.

## Look for copies

- **By hand, on a fixed day**: search the stores for your name, its misspellings, your main keywords and the first sentences of your description. Set alerts in search engines.
- **Pictures:** compare new finds with fingerprints of your icon, key art, screenshots and trailer ([leak tracing](leak-tracing.md)). Similarity of text or style by AI models brings many false hits; use it only to sort the list for a person.
- **Code:** search public repositories for rare names or texts from your code. GitHub has a removal procedure.
- **Respect the terms.** Steam's agreement forbids bots on its services: no scraper there. Use official interfaces within their rules. The terms of the other stores were not read.
- Players report clones faster than tools do. Give them an address.

## When you find one

1. **Save first, contact later**: page address, date, screenshots, video of the game, price, publisher, a bought copy with receipt. Note who saved what and when. Do not take the other game apart: comparing what is visible is normally enough, and a lawyer decides about more.
2. **Name what was taken**: your files, your code, your pictures, your name, or only the idea. For the last one stop here.
3. **Rule out harmless reasons**: same bought asset pack, licensed music, a common genre convention, a fan project, a partner.
4. **Choose the smallest effective step:**

| Case | Step |
| :--- | :--- |
| Your files or pictures in a store | The store's own copyright form. US law fixes the contents (17 USC 512(c)(3)) |
| Your name or icon imitated | Report under the store's rule on impersonation (Apple 4.1, Google Play's impersonation and spam rules), plus the trademark form if you have one |
| Your code public on GitHub | GitHub's DMCA procedure. In the US the content returns 10 to 14 business days after a counter notice unless you sue (17 USC 512(g)) |
| Illegal content at a service in the EU | The notice procedure under the Digital Services Act: exact address and reasons |
| Your repacked build | Store report, and close the server side for that build ([integrity](integrity.md)) |
| Leaked secret or partner's breach | Lawyer first. Block access at once |
| Similar game without taken parts | No notice. Better: updates, brand, community |

5. **A person decides and signs.** Never send notices automatically. In the US a knowingly false claim makes you liable (17 USC 512(f)), and Steam's form is signed under penalty of perjury.
6. Expect the copy to return under another name. Keep the file.

**Check:** once a year, take one old release and prove from the archive alone what you made, when, and who transferred the rights.

*Evidence: [findings](../../research/game-protection/findings/detection-legal.md) L-F01 to L-F21. Trademark registration, monitoring terms of other stores and US patents on mechanics were not researched. The US cases were read in an encyclopedia, not in the decisions. Forms of Apple, Epic and itch.io were not read. Steps and search methods are reasoning.*
