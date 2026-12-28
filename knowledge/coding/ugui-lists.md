# uGUI scrolling lists: inventory, leaderboard, chat, shop (`ScrollRect`, recycled cells)

For lists on a `Canvas`. The general rules are in [uGUI](ugui.md); UI Toolkit has its own [lists](ui-toolkit-lists.md).

Long lists **must be virtualized (recycled)**: instantiate only the visible area plus a buffer (about the viewport count + 2 rows), and recycle off-screen cells by rebinding their data as you scroll. A plain ScrollRect holding every item pays about 2-3 µs per item (IL2CPP; slower on CoreCLR) in every frame it scrolls, with no rebuild at all, plus a slow open ([numbers](../../numbers/ui.md#ugui-scrolling-lists)).

- **Fixed-height rows: a hand recycler.** Listen to `ScrollRect.onValueChanged`, compute the first visible index from the content offset, and for each cell whose index changed set its anchored position and rebind it. It allocates nothing and rebuilds no layout; a scrolled frame cost at least 40x less than with the plain ScrollRect at 1,000 items, and over 150x less at 10,000.
- **Rows of different height: the same recycler with an array of start offsets** (the heights added up). A binary search finds the first visible row, and each cell gets its own offset and height. Work out a height when the data of the row changes, not while scrolling; after a change add up again from that row on. **Grid: one recycled row per grid line**, with its cells inside. Code for all of it, also horizontal, with jump to a row, snap and endless loop: [variable lists](ugui-variable-lists.md) (rows of different height [timed](../../numbers/ui.md#list-with-rows-of-different-height)).

Inside a cell:

- **Cache component references** at acquisition time (attach a View script to the cell that holds the references; never `transform.Find` each time).
- **Clip the list with `RectMask2D`**, not `Mask` ([why](ugui.md#draw-calls-and-render-mode)). A mask in every cell: [many equal masks](ugui-effects.md#masks).
- **Fixed-height rows: no layout group or `ContentSizeFitter`** that stays enabled, in the cell or on the content: the recycler computes the coordinates ([why](ugui.md#what-rebuilds-a-canvas)).
- **Few elements per cell**: each image and each text costs in every rebuild and every scrolled frame, a TextMeshPro text a little even while nothing changes. "5x Iron sword" is one label, not two. Show a state with what is already there: `button.interactable` tints the row by itself, an extra marker that is switched with `enabled` is one more graphic and makes garbage when it changes. One label and one marker less per row took 14 % off the frame on IL2CPP and about a third on CoreCLR when the rows refresh ([numbers](../../numbers/ui.md#ugui-scrolling-lists)).
- **Row text from one reused `StringBuilder`** with `SetText(builder)`, not one stored string per entry of the list.
- **Text without word wrap and Auto Size** ([how](ugui.md#set-text-without-garbage)), and Raycast Target off on everything that is not clicked.
