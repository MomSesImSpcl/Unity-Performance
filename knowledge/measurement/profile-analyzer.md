## Profile Analyzer: comparing captures

Healthy captures, overhead, where to run the Profiler: [profiler practice](profiler-practice.md).

### Profile Analyzer techniques

- **Median vs. longest frame**: load the same capture on both sides of Compare; right-click the top graph > Select Median Frame, the bottom > Select Longest Frame. The marker table shows what the spike frame does extra.
- **Order by frame duration** (right-click > Order By Frame Duration) on both sides, then select ranges that include or exclude outliers to compare typical frames with the worst ones.
- **Depth filter** (`PlayerLoop` = 1): script `Update` is at depth 4 in Development player captures, 5 in Play mode; depth 4 also holds engine markers (about 230, 8 of them `.dll!`), so add the `.dll!` name filter. A custom player loop, or script code run from coroutines, `async` continuations or events, sits at other depths. Filter animation or physics the same way.
- Data: Pull Data takes the capture open in the Profiler (open a saved `.data` there first); Load Data reads only the Analyzer's own `.pdata`. Keep the original `.data` files.
- Before/after: same repeatable (ideally scripted) playthrough; clear the Profiler between the two recordings.
- **Version and statistics**: 6000.6.11f1 bundles Profile Analyzer 1.4.2, whose Thread Summary counts the first selected frame twice and skews thread medians and quartiles (fixed in 1.5.0): upgrade when the Package Manager offers 1.5.0 before reading thread medians. Marker statistics cover only frames where the marker occurs, take the lower-middle element as median and include no significance test: compare marker frame counts as well as medians.
