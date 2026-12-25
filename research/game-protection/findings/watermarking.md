# Watermarking, provenance and fingerprinting
Read 2026-12-25. Source IDs: see ../sources.md.

## Findings
### W-F01: C2PA proves that provenance data is signed and untampered
- Claim: Hashes and signatures detect tampering with the provenance data and asset binding. Trust rests on the identity of the claim generator's signing certificate, with trusted time-stamps.
- Source: W23
- Evidence: E1
- Use: Sign official trailers and key art if outlets will check them.

### W-F02: C2PA does not say the content is true or whose it is
- Claim: Content Credentials make no value judgment about whether the data is true, only whether it is well formed and free from tampering.
- Source: S14
- Evidence: E1
- Use: Not proof of authorship by itself.

### W-F03: C2PA manifests can simply be removed
- Claim: C2PA offers no protection against complete removal of manifests. Soft bindings such as invisible watermarks can help find a manifest that is no longer embedded.
- Source: W23, S14
- Evidence: E1
- Use: Never expect credentials to survive a copier.

### W-F04: Generative regeneration removes pixel-level invisible image watermarks
- Claim: Adding noise and rebuilding the image with denoising or diffusion models removed marks across four pixel-level schemes, better than earlier attacks. Watermarks that change the image while keeping its meaning held up better.
- Conditions: Still images; preprint.
- Source: W05 (arXiv 2306.01953)
- Evidence: E2
- Use: An invisible image mark traces careless copying only.

### W-F05: Small adversarial changes can evade watermark detection
- Claim: A small imperceptible perturbation made watermarked AI images escape detection, with less change than JPEG, blur or brightness edits need.
- Conditions: Detection of AI-generated images; preprint.
- Source: W21 (arXiv 2305.03807)
- Evidence: E2
- Use: Same as W-F04.

### W-F06: A benchmark found weaknesses in several modern image watermarks
- Claim: WAVES tests distortions, diffusion attacks and adversarial attacks and reports previously unnoticed weaknesses in several modern methods.
- Conditions: Abstract only read.
- Source: W51 (arXiv 2401.08573)
- Evidence: E2
- Use: Ask any vendor which of these classes its mark was tested against.

### W-F07: Learned watermarks are open to copy and removal attacks
- Claim: An evaluation of watermarking in foundation-model latent space found vulnerabilities to removal and to copying a mark onto other content.
- Source: W12 (arXiv 2409.18211), abstract
- Evidence: E2
- Use: A found mark is evidence to weigh, not proof; it could have been copied.

### W-F08: TrustMark is an image watermark with its own remover
- Claim: TrustMark embeds marks in images of any resolution, trained against perturbations, and its authors also provide a remover network for re-marking.
- Source: W11 (arXiv 2311.18297), abstract
- Evidence: E2
- Use: A candidate for marking builds' art previews; test with your own edits.

### W-F09: Session watermarking of video traces a leak afterwards
- Claim: A/B watermarking makes two variants of each segment and gives each session its own sequence, which can be read back from a leaked copy. It acts after a leak and can be attacked by combining several copies (collusion).
- Conditions: Commercial (for example Irdeto TraceMark with AWS MediaLive). Needs segmented streaming.
- Source: W60 (search summary of AWS and vendor pages, not read in full)
- Evidence: V
- Use: For trailers or remote playtests streamed as video. For most small studios a visible per-tester overlay is simpler (E0).

### W-F10: Mesh watermarks face connectivity attacks, cropping especially
- Claim: Simplification, remeshing, subdivision and cropping are the classic attacks that change connectivity; the authors of one deep method say robustness to some, such as cropping, is hard to design by hand, and add trained attack layers for chosen cases.
- Conditions: Research preprint; its robustness covers only the attacks it was trained with.
- Source: W53 (arXiv 2109.07202)
- Evidence: E2
- Use: No off-the-shelf guarantee for marking game meshes. Keep dated source files as evidence instead.

### W-F11: Chromaprint identifies audio, it does not mark it
- Claim: Chromaprint is the client library of AcoustID that extracts fingerprints from audio.
- Source: W07
- Evidence: E1
- Use: Can help find your music reused; robustness to deliberate edits was not stated.

### W-F12: PDQ recommends distance 31 or less and dropping low-quality hashes
- Claim: PDQ is a 256-bit image hash. Recommended start: match at Hamming distance 31 or less; discard hashes with quality 49 or lower. Tune on your own data.
- Source: W02 (threshold section)
- Evidence: E1
- Use: Scan store screenshots and icons for reuse; confirm every match by eye.

### W-F13: PDQ is not rotation invariant
- Claim: PDQ can compute eight hashes for rotations by 90 degrees and flips, with no exact rotational invariance.
- Source: W24 (hashing paper)
- Evidence: E1
- Use: Perceptual hashes find near copies, not redrawn or AI-restyled art (E0).

### W-F14: TMK matches videos
- Claim: TMK (Temporal Match Kernel) is Meta's video similarity algorithm.
- Source: W25
- Evidence: E1
- Use: For finding re-uploads of trailers. Not for gameplay imitation.

### W-F15: A pseudonymous player ID in a watermark is personal data
- Claim: GDPR Art. 4 counts online identifiers as identifying; Recital 26: pseudonymised data that can be linked with additional information is data on an identifiable person.
- Conditions: EU (and EEA).
- Source: W15, W55
- Evidence: E1
- Use: A tester ID burned into a build or stream is personal data while you hold the list.

### W-F16: Marking testers needs a lawful basis and data minimisation
- Claim: Art. 6 lists consent and legitimate interests (balanced against the person's rights, stricter for children) among the bases. Art. 5 requires lawful, fair, transparent processing, purpose limits, minimisation and storage limits.
- Conditions: EU. Which basis fits a given test is a legal judgment.
- Source: W13, W14
- Evidence: E1
- Use: Tell testers in the test terms and privacy notice that builds are marked, why and for how long; store only the mapping needed and delete it. Ask a lawyer when minors take part.

## Open
- NexGuard documentation: page returned 404. Forensic watermarking pages not read in full.
- GDPR Art. 13 information duties: the page was fetched but not checked.
- Robustness of Chromaprint and TMK to edits: not stated in the pages read.
- A dedicated survey of 3D mesh watermarking: none read.
- False positive rates for PDQ: not found as a number.
- Wrong guesses in the source lists: W03, W04, W06, W08 are unrelated papers.
