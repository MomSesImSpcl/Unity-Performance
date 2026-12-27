# Package overrides

Copy this file to `.unity-handbook/package-overrides.md` in your project and commit it there. Plugin updates never touch that copy: the plugin only reads it.

Your project's own choices win over the Unity packages the Unity-Handbook plugin suggests. Agents read this file before suggesting or using a Unity package. They never create, edit or migrate it unless you ask, and they never fill in a docs link: add each link yourself.

## Replaces a Unity package

One row per Unity package you replace. The first column holds the package name from the plugin's package catalog (`knowledge/packages/INDEX.md`).

| Unity package | Use instead | Docs | Notes |
| --- | --- | --- | --- |
<!-- Example (rows inside this comment are ignored):
| `com.unity.inputsystem` | Rewired | https://guavaman.com/projects/rewired/docs/ | All input goes through Rewired; never add the Input System. |
-->

## Other tools the project uses

Tools with no Unity package counterpart, so agents do not rebuild what they already do.

| Tool | Covers | Docs | Notes |
| --- | --- | --- | --- |
<!-- Example:
| Odin Inspector | Custom Inspectors and drawers | https://odininspector.com/documentation | Prefer Odin attributes over hand-written editors. |
-->
