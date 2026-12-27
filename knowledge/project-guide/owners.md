# Who owns a value, wanted copies and competing truths, what a contract promises, GameObjects with Entities

To find the owner in code that exists. Planning who decides in a new multiplayer or online design: [who decides](../coding/who-decides.md). A class named `Manager` or a document that says "source of truth" is only a lead: follow what really writes.

## Find the owner

- **Who decides** the valid value, in which lifetime or network role?
- **Who writes it:** methods, callbacks, imports, migrations, editor tools?
- **Which copies exist:** cache, UI, prediction, default in an asset, replicated value?
- **When are copies refreshed or thrown away,** and what happens after an error, a reconnect, a scene unload, a reset?
- **What is saved,** in which format, and how does it get back into the running game?

For a ScriptableObject find out which it is: fixed data, state shared on purpose, or a copy per session. New code does not write serialized fields of a shared asset at run time ([ScriptableObjects](../coding/scriptableobjects.md)).

## Wanted copies and competing truths

Several copies are fine when it is clear which one decides and how the others follow. Example: the server owns the accepted items, the client predicts a move, the HUD shows a cache, the save writes the accepted state. It is a fault when HUD and server both change the inventory on their own.

Do not merge code only because it looks double: check on the server and prediction on the client do different jobs. If it is unclear who decides, find out what happens today and write the open question down before you merge anything. Several writers can be right with a fixed rule for conflicts, and shared data that nobody changes needs no manager.

## Start and end of a lifetime

Find who creates an object or resource, when it is ready, who holds it and who releases it; the owner of a feature need not be the owner of what it loads. Use the project's existing start-up, never add a second one. Objects in the scene, inactive objects, objects created later and additive scenes start in a different order. How to write it: [lifecycle](../coding/lifecycle.md), [scenes](../coding/scenes.md).

## Contract of existing code: what it promises, order, failures

Look for the supported way in before you reach into foreign code. How to design a new one: [dependencies](../coding/systems.md). Write down only what is expensive to find out: inputs and results, what must be true before, what stays true, who may change what, order, what happens on failure and on a repeated call, thread or world, compatibility, the code and its tests.

For an event: can it come before the listener is ready, after it is gone, twice, or during a scene change?

While an old and a new way in exist side by side, note who passes calls on, who still uses the old one and when it goes away. If two models stay on purpose (authoring and runtime, client and server, simulation and view), name the difference and who converts.

## GameObjects together with Entities

- Name the bridge that converts between both sides, and the direction: which side decides, which side only shows it.
- Follow the ids and the mapping over their whole life. A destroyed scene object can leave a dead bridge although everything compiles.
- Client and server worlds can run different systems. That a type is shared does not show in which world or order its system runs: look at the world filter, update group, queries and what writes the component.
- Extend the existing system and its authoring component. Do not put a MonoBehaviour manager beside an ECS system because you searched only `Assets/Scripts`.
- Check the right worlds, baking, unload and reload, and the clean-up of the bridge. Basics of the package: [ecs](../coding/ecs.md).
