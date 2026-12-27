# uGUI scrolling lists: inventory, leaderboard, chat, shop (`ScrollRect`, recycled cells)

For lists on a `Canvas`. The general rules are in [uGUI](ugui.md); UI Toolkit has its own [lists](ui-toolkit-lists.md).

Long lists **must be virtualized (recycled)**: instantiate only the visible area plus a buffer (about the viewport count + 2 rows), and recycle off-screen cells by rebinding their data as you scroll. A plain ScrollRect holding every item pays about 2-3 µs per item (IL2CPP; slower on CoreCLR) in every frame it scrolls, with no rebuild at all, plus a slow open ([numbers](../../numbers/ui.md#ugui-scrolling-lists)).

- **Fixed-height rows: a hand recycler.** Listen to `ScrollRect.onValueChanged`, compute the first visible index from the content offset, and for each cell whose index changed set its anchored position and rebind it. It allocates nothing and rebuilds no layout; a scrolled frame cost at least 40x less than with the plain ScrollRect at 1,000 items, and over 150x less at 10,000.
- **Variable sizes or grids: [LoopScrollRect](https://github.com/qiankanglai/LoopScrollRect)** 1.1.6 (MIT). Its frame time is within noise of the hand recycler, but it allocates 116 B per frame (379 B on CoreCLR) and rebuilds its layout as rows cross the edge. It recycles only when it moves the content itself (drag, wheel, inertia, `ScrollToCell`): a tween or snap helper that writes `content.anchoredPosition` directly scrolls into an empty viewport.

Inside a cell:

- **Cache component references** at acquisition time (attach a View script to the cell that holds the references; never `transform.Find` each time).
- **Clip the list with `RectMask2D`**, not `Mask` ([why](ugui.md#draw-calls-and-render-mode)). A mask in every cell: [many equal masks](ugui-effects.md#masks).
- **Fixed-height rows: no layout group or `ContentSizeFitter`** that stays enabled, in the cell or on the content: the recycler computes the coordinates ([why](ugui.md#what-rebuilds-a-canvas)). LoopScrollRect is the exception: it needs the layout group on its content.
- **Few elements per cell**: each image and each text costs in every rebuild and every scrolled frame, a TextMeshPro text a little even while nothing changes. "5x Iron sword" is one label, not two. Show a state with what is already there: `button.interactable` tints the row by itself, an extra marker that is switched with `enabled` is one more graphic and makes garbage when it changes. One label and one marker less per row took 14 % off the frame on IL2CPP and about a third on CoreCLR when the rows refresh ([numbers](../../numbers/ui.md#ugui-scrolling-lists)).
- **Row text from one reused `StringBuilder`** with `SetText(builder)`, not one stored string per entry of the list.
- **Text without word wrap and Auto Size** ([how](ugui.md#set-text-without-garbage)), and Raycast Target off on everything that is not clicked.
