# Check of a whole architecture, only on request

Only when the user asks for a broad look. Normal work needs [find your way](find-your-way.md) only.

1. Agree on the question and the limits: understand the structure, find drift from the plan, cycles, unclear owners, weak places, or whether a migration is possible.
2. List the features, assemblies and packages, start-up, who decides and how long things live, content and build steps, what must stay compatible, and existing documents. Test the claims of the map on typical code and assets; look wider where they do not hold, and name what you did not sample.
3. For each finding: where you saw it, which rule or intention of the project it breaks, what it can cause, how sure you are, a limited improvement. Tell facts from taste.
4. Deliver a corrected map, findings sorted by effect and certainty, and an order of small steps. Say what you did not look at. A large check does not call for a large rewrite: changes need the user's yes.

Reviews of a change or a class: [review](../coding/review.md). Speed: [performance review](../workflows/perf-review.md).
