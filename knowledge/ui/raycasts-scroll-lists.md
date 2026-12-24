## 3. Raycasting and events

- **Turn Raycast Target off by default**: Image/Text/RawImage have it checked on creation, yet 95% of elements never need to receive clicks. Audit the whole project (an editor script can batch-disable them) — GraphicRaycaster's traversal cost is proportional to the number checked.
- Set `CanvasGroup.blocksRaycasts = false` wholesale on decorative full-screen UI layers.
- Delete redundant GraphicRaycaster components (each raycast traverses every Raycast Target under its own Canvas).

## 4. Scrolling lists (inventory / leaderboard / chat)

Long lists **must be virtualized (recycled)**: instantiate only the visible area plus a buffer (about the viewport count + 2 rows), and recycle off-screen cells by rebinding their data as you scroll. A plain ScrollRect holding every item pays about 2-3 µs per item in every frame it scrolls, with no rebuild at all, plus a slow open: 1,000 two-graphic cells cost 1.8 ms per frame and 0.18 s to create, 10,000 cost 29 ms and 1.2 s (6000.7.1f1 IL2CPP player, i7-5930K; slower on CoreCLR).

- **Fixed-height rows: a hand recycler.** Listen to `ScrollRect.onValueChanged`, compute the first visible index from the content offset, and for each cell whose index changed set its anchored position and rebind it. It allocates nothing, rebuilds no layout and cost 0.04 ms per frame at 1,000 items and 0.19 ms at 10,000 in the same player.
- **Variable sizes or grids: [LoopScrollRect](https://github.com/qiankanglai/LoopScrollRect)** 1.1.6 (MIT). Its frame time is within noise of the hand recycler, but it allocates 116 B per frame (379 B on CoreCLR) and rebuilds its layout as rows cross the edge (0.8 times per frame in the test). It recycles only when it moves the content itself (drag, wheel, inertia, `ScrollToCell`): a tween or snap helper that writes `content.anchoredPosition` directly scrolls into an empty viewport.
- UI Toolkit: its `ListView` virtualizes ([lists](ui-toolkit-lists-picking.md)).
- Pair it with: caching component references inside a cell at acquisition time (attach a View script to the cell that holds the references; never `transform.Find` each time).

## Raycaster settings

- GraphicRaycaster **Ignore Reversed Graphics** (on by default): leave it on so the raycaster skips graphics facing away from the camera. The source e-book phrases this as "Disable Reversed Graphics" (unverified wording: check the checkbox state in your Unity version).
