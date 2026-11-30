## §5 Review quick checklist

- This PR implements one requirement — why did it touch N modules? Is the boundary drawn wrong?
- Among the new imports/usings/includes, are any of them reverse or cross-layer dependencies?
- Of the newly public types and methods, which could actually be internal or package-private? (A public surface that only ever grows is where rot begins.)
- Is the event publishing a *fact* or a *command*?
- Are there any new `Instance` calls or new globally mutable state?
