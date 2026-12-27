# GF-T05: 50 Camera Mistakes, John Nesky (thatgamecompany), 2014

- Source: https://gdcvault.com/play/1020460/50-Camera
- Read: whole (automatic transcript)
- Kind: talk
- Checked against the original: GDC Vault listing (title, speaker, company, GDC 2014, Programming). Slides and video not compared. Mistake numbers follow the spoken list.

## Findings
The source is mainly third-person dynamic cameras, learned on Journey. Numbers in brackets are mistake numbers; each bullet states the right behaviour.

### GF-T05-F01: Choose the simplest camera that works and design levels with it
- Evidence: practice
- Says:
  - Prefer first person or a fixed angle when a free-angle third-person camera is not needed, especially with little time (1).
  - Design levels and camera behaviour together; a known fixed angle lets levels be built around it (2).
  - Do not solve everything with one general constraint optimiser: results become unpredictable and undesignable; prioritise explicit rules (50).
- When: Project setup.
- Where: mistakes 1, 2, 50
- For: camera, genre

### GF-T05-F02: Store camera state relative to the avatar and resolve rules per degree of freedom
- Evidence: practice
- Says:
  - Keep yaw, pitch, distance and offsets relative to the avatar; convert to a quaternion late. Rotate around the avatar, never in place (3).
  - Sort constraints by the seven degrees of freedom (yaw, pitch, roll, three offsets, field of view) and prioritise within each, so opposing pushes do not cancel. Player input outranks obstacle avoidance (8).
- When: Third person orbit cameras.
- Where: mistakes 3, 8
- For: camera, input

### GF-T05-F03: Keep line of sight to the avatar
- Evidence: practice
- Says:
  - A shorter default distance breaks sight less often (4).
  - Cast side "whisker" rays and swing away before an obstacle arrives instead of snapping closer; an instant pull-in looks like a cut with too small an angle change (5).
  - If the player steers toward the obstacle, obey and move closer gradually (6, 7).
  - Thin columns may hide the avatar briefly: tag them and swing past outside (9), but never let the camera pass into them (sphere check) (10).
  - Rise over hills and dunes instead of swinging sideways (11).
  - Backed into a corner: detect behind the camera and move closer, no swing (12).
  - Keep walls far enough (avatar collider wider than the model) that the near plane never cuts the avatar (13).
  - If the avatar passes through an opaque surface, cut (17).
- When: Dynamic third person. Ray results can be reused over frames.
- Where: mistakes 4 to 13, 17
- For: camera

### GF-T05-F04: Derive distance and field of view from pitch
- Evidence: practice
- Says:
  - Low angle: come closer along a smooth curve that anticipates the floor; looking down: pull back (14).
  - Widen field of view when looking up at the sky (15).
  - Change pitch, distance and field of view from one driver so subjects do not grow then shrink; apply other modifiers as offsets or multipliers on that base (16).
  - Slow down before the pitch limit instead of stopping hard (47).
- When: Orbit cameras.
- Where: mistakes 14 to 16, 47
- For: camera

### GF-T05-F05: Cuts and transitions cost orientation
- Evidence: practice
- Says:
  - A cut changes what stick-up means: cut only when safe, or hide it in a transition (18).
  - Make the new view show landmarks, since cuts destroy the player's dead reckoning (19).
  - Do not swap left and right of subjects across a cut, mainly in cutscenes, and end cutscenes showing what the player needs (20).
  - Fast smooth transitions can sicken more than a cut (46).
- When: Scripted cameras and cuts.
- Where: mistakes 18 to 20, 46
- For: camera, input, accessibility

### GF-T05-F06: Look ahead for the player
- Evidence: practice
- Says:
  - Show ground at the feet and distant goals, not only the avatar (21).
  - Do not rely on players steering the camera (22).
  - While running, drift yaw behind the velocity, not the stick; against a wall or world boundary turn toward the way out (23).
  - Align the view so the distance that matters lies in the screen plane, for example straight along a narrow walkway (24).
  - Ray ahead and pitch down at drops, which also lets the camera clear the edge in a fall (25).
  - Follow average slope with rays ahead, not the ground normal underfoot (26).
  - In flight or with limited air time, show the landing area as fuel runs out (28; separate logic per movement mode).
- When: Third person traversal.
- Where: mistakes 21 to 26, 28
- For: camera, movement

### GF-T05-F07: Off-centre framing conflicts with stick aiming
- Evidence: practice
- Says: Offset the avatar by sliding the camera, not rotating it, and only while standing; re-centre when the player moves or uses the stick, because players aim the stick from screen centre. Vehicles steered by throttle plus left and right may stay off centre (27).
- When: Camera-relative movement.
- Where: mistake 27
- For: camera, input

### GF-T05-F08: Scripted hints guide but must not fight the player
- Evidence: practice
- Says:
  - Add level-authored hints for what matters; rays only know geometry. Small cramped spaces need them most (29).
  - Against getting lost, turn the camera toward the goal or after large backtracking instead of arrows (30; a preference).
  - Nearby targets: pull back or sideways, do not spin to look at them (31). Distant targets: rotate, translating changes nothing (32).
  - Keep the avatar from covering the target: tilt down or offset (33).
  - Let players override hints; override player control only when everything needed is already on screen (34).
  - After manual camera input wait before a hint resumes, or until the player moves (35).
  - Release hints for experts and repeat visitors (36).
- When: Cameras mixing automatic and manual control.
- Where: mistakes 29 to 36
- For: camera, environment, input

### GF-T05-F09: Camera input settings
- Evidence: practice
- Says:
  - Offer axis inversion (37).
  - Let players disable secondary inputs such as gyro tilt that move the camera by accident (38).
  - Use an S-shaped stick response so slow fine adjustment is possible (39).
- When: Any user-controlled camera.
- Where: mistakes 37 to 39
- For: camera, input, accessibility

### GF-T05-F10: Smooth, but bounded, and calm enough not to sicken
- Evidence: practice
- Says:
  - Give a lagging pivot a maximum screen distance so the avatar cannot leave view; look ahead in the run direction after sustained running (40).
  - Avoid narrow field of view and tight zoom that force fast scrolling; offer or default to a wider field of view, above all in first person (41).
  - Rapid field-of-view changes (scope, boost) can trigger sickness (42).
  - Shake: offer reduction or off (43). Head bob: offer off (44).
  - Do not copy each jump into camera height; hold until the avatar lands higher or damp it like an elastic band (45).
- When: All games; strongest in first person.
- Where: mistakes 40 to 45
- For: camera, accessibility

### GF-T05-F11: Comfort needs testing and alternatives
- Evidence: practice
- Says:
  - Do not ship exclusively for head-mounted VR; some players cannot use it (48; dated 2014).
  - Test with varied people, including children and strangers, and make it easy to admit feeling sick (49).
  - Sickness triggers differ between people; one combined comfort toggle may not fit all, and listed options help players find their trigger (questions).
- When: Playtesting and settings.
- Where: mistakes 48, 49, questions
- For: accessibility, evaluation

## Conflicts
- Against GF-T02, which urges shake almost everywhere.
- "Widen field of view" meets fairness concerns in competitive shooters (audience question); the speaker would allow it for all.
- A lazy follow (GF-T03-F05) needs the screen limit of mistake 40.

## Follow up
- Mark Haigh-Hutchinson, "Real-Time Cameras" (book; name corrected from a misheard transcript, unsure).
