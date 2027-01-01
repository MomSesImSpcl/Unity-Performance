# Watermarks and leak tracing

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

A mark does not stop a leak. It can tell you which copy leaked. It is worth it when few, known people get something secret. For a public demo it is worth nothing.

## Choose the mark

| Mark | Survives | Fails | Cost |
| :--- | :--- | :--- | :--- |
| **Visible text**: name or short number across the picture, moving or in several places | Screenshots, video compression, scaling, filming with a camera | Cropping or covering, if it sits in one corner | A small overlay. Disturbs the view: use low contrast and test readability |
| **Build number per recipient** in the start screen, log and crash report | Passing on the build | Footage that does not show it | One build per person: build time, storage, no shared patches |
| **Same build, mark from the account** after sign-in | Footage | Offline copies without sign-in | Small. Best choice for larger groups with a server |
| **Small differences per recipient**, such as an object, a word or a color | Compression, scaling, cropping if there are several | Two recipients comparing their copies | Work per recipient; a list of who has what |
| **Invisible picture mark** | Light compression, depending on the method | Regeneration by AI models removed marks at pixel level in tests; small targeted changes defeat detectors | Library, processor or graphics time, false hits |
| **Stream mark per session** by the provider | Recording of the stream | Combining several copies | Provider's price |
| **Mark in meshes or textures** | Little: export, optimization, cropping and compression destroy most | Research stage, no ready guarantee | Not recommended |
| **Audio mark** | Not covered by the sources read | – | – |

**Default for a private test:** a visible number per account, drawn by the game after sign-in, plus the same number in logs. Add builds per recipient only for press and partners, and small differences only for the most secret material.

**Ready code:** [TesterMark.cs](templates/TesterMark.cs) with its [assembly](templates/TesterMark.asmdef). It repeats the number over the whole picture and moves it slowly, so that half of a picture still contains a whole number. It writes it into the log and hands it to Unity's crash reporting. Without a valid number it shows `NO NUMBER`.

- **Testers sign in:** one build for all, the server sends the number.
- **A copy per person, on desktop:** build once, then put a file with the number into each finished copy. This saves the build per person. The recipient can delete or change the file; then the picture shows `NO NUMBER` or a number that is not in your list. Where that is not enough, compile the number into a build per person.

## Keep the list

- A number, not a name, in the picture. Draw it at random with 6 digits: with numbers that count up, a tester can take the one of somebody else. The list that connects numbers and people is kept apart, with access for two or three people.
- Write for each copy: number, recipient, date, build, file hash, channel, end date.
- **Before you accuse anybody:** a mark shows which copy was the source, not who passed it on. Accounts get stolen, screens get filmed by others, marks can be copied onto other pictures. A person compares, asks and decides. No automatic punishment.

## Data protection (EU)

A tester number is personal data as long as the list exists (GDPR Art. 4 and Recital 26). So:

- say in the invitation and the privacy notice that copies are marked, why, and for how long;
- have a legal basis (Art. 6), often a legitimate interest that you weigh against the tester's; consent must be free;
- store as little as possible and delete the list when the content is public (Art. 5);
- ask a lawyer when minors take part, when employees are tested, or outside the EU, where other rules apply.

A secret mark without any notice is a legal risk and deters nobody.

## Signed origin (C2PA)

C2PA attaches a signed statement about the origin to a picture or video. It shows changes to that statement. It does not prove that the content is true or that it is yours, and anyone can remove it completely. Useful for official trailers and press pictures if the receiving side checks it. Useless against copiers.

## Fingerprints: find copies, not leaks

A fingerprint is computed from the finished file, nothing is added. It finds near copies of your pictures, trailers and music in other places.

| Kind | Tool | Notes |
| :--- | :--- | :--- |
| Pictures | PDQ | Recommended start: distance 31 of 256 or less, ignore pictures with quality 49 or lower. Rotated and mirrored pictures need extra hashes. Redrawn or restyled art is not found |
| Video | TMK (Meta) | Finds re-uploads. Robustness against edits was not stated on the pages read |
| Audio | Chromaprint | Finds the same recording. Same remark |

A match is a reason to look, never proof. Next steps: [clones and law](clones-and-law.md).

**Check:** film the screen with a phone, compress the clip, crop it to half: can you still read the number and find the right line in the list? Turn the mark off for release builds and search the release for the code.
**Undo:** the overlay belongs to an assembly with a define constraint for test builds. Delete the list at its end date.

*Evidence: [findings](../../research/game-protection/findings/watermarking.md) W-F01 to W-F16. "Survives" and "fails" for visible marks, builds and differences are reasoning. The invisible picture marks were tested by others on still images.*
