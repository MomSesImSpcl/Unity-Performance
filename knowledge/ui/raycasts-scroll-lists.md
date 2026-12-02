## 3. Raycasting and events

- **Turn Raycast Target off by default**: Image/Text/RawImage have it checked on creation, yet 95% of elements never need to receive clicks. Audit the whole project (an editor script can batch-disable them) — GraphicRaycaster's traversal cost is proportional to the number checked.
- Set `CanvasGroup.blocksRaycasts = false` wholesale on decorative full-screen UI layers.
- Delete redundant GraphicRaycaster components (each raycast traverses every Raycast Target under its own Canvas).

## 4. Scrolling lists (inventory / leaderboard / chat)

Long lists **must be virtualized (recycled)**: instantiate only the visible area plus a buffer (about the viewport count + 2 rows), and recycle off-screen cells by rebinding their data as you scroll. Laying out several hundred cells directly means a frozen open, a memory explosion, and a rebuild storm while scrolling.

- Hand-rolled: listen to `ScrollRect.onValueChanged`, compute the first visible index from the content offset, and move cells by changing their anchored positions.
- Off the shelf: LoopScrollRect, EnhancedScroller, or non-UGUI solutions all work — what matters is the *recycling* semantics.
- Pair it with: caching component references inside a cell at acquisition time (attach a View script to the cell that holds the references; never `transform.Find` each time).

## Raycaster settings

- GraphicRaycaster **Ignore Reversed Graphics** (on by default): leave it on so the raycaster skips graphics facing away from the camera. The source e-book phrases this as "Disable Reversed Graphics" (unverified wording: check the checkbox state in your Unity version).
