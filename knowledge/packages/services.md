## Unity Gaming Services (UGS)

Open when a feature needs a backend, player accounts, cloud data or live ops.

- [`com.unity.services.authentication`](https://docs.unity3d.com/Packages/com.unity.services.authentication@3.9/manual/index.html): Sign players in to Unity Gaming Services; other UGS packages need it.
- [`com.unity.services.playeraccounts`](https://docs.unity3d.com/Packages/com.unity.services.playeraccounts@1.0/manual/index.html): Unity Player Accounts sign-in; merged into `com.unity.services.authentication` 3.1.0, do not add it.
- [`com.unity.services.cloudcode`](https://docs.unity3d.com/Packages/com.unity.services.cloudcode@3.1/manual/index.html): Write and deploy server-side Cloud Code scripts and modules from the Editor.
- [`com.unity.services.cloudsave`](https://docs.unity3d.com/Packages/com.unity.services.cloudsave@3.4/manual/index.html): Store player and game data in the cloud (Cloud Save SDK). Conflicts, limits: [saves in the cloud](../coding/save-sync.md).
- [`com.unity.services.economy`](https://docs.unity3d.com/Packages/com.unity.services.economy@3.5/manual/index.html): Virtual currencies, inventory and purchases; no new sign-ups since September 8, 2026 ([replacements](replacements.md)).
- [`com.unity.services.leaderboards`](https://docs.unity3d.com/Packages/com.unity.services.leaderboards@2.4/manual/index.html): Stores, sorts and ranks player scores; configs deploy via the Deployment package.
- [`com.unity.services.friends`](https://docs.unity3d.com/Packages/com.unity.services.friends@1.4/manual/index.html): Gives players a social system that fits alongside other Unity services.
- [`com.unity.services.moderation`](https://docs.unity3d.com/Packages/com.unity.services.moderation@1.0/manual/index.html): Protects players in text and voice chat; players can report toxic behavior.
- [`com.unity.remote-config`](https://docs.unity3d.com/Packages/com.unity.remote-config@4.3/manual/index.html): Change game settings and design for players without shipping a new app version.
- [`com.unity.services.apis`](https://docs.unity3d.com/Packages/com.unity.services.apis@1.1/manual/index.html): Low-level access to Unity cloud services through Game, Server, Trusted and Admin API clients.
- [`com.unity.services.deployment`](https://docs.unity3d.com/Packages/com.unity.services.deployment@1.8/manual/index.html): Shared interface and tooling to sync UGS service config files to the servers.
- [`com.unity.services.tooling`](https://docs.unity3d.com/Packages/com.unity.services.tooling@1.5/manual/index.html): Editor integration for Unity cloud services, incl. Config as Code for Access Control.
- [`com.unity.services.analytics`](https://docs.unity3d.com/Packages/com.unity.services.analytics@6.3/manual/index.html): Unity Gaming Services Analytics SDK for sending player events.
- [`com.unity.services.push-notifications`](https://docs.unity3d.com/Packages/com.unity.services.push-notifications@4.0/manual/index.html): Push Notifications SDK for sending remote notifications to players.
- [`com.unity.services.user-reporting`](https://docs.unity3d.com/Packages/com.unity.services.user-reporting@2.0/manual/index.html): Collect feedback and other information from users.
- [`com.unity.services.cloud-diagnostics`](https://docs.unity3d.com/Packages/com.unity.services.cloud-diagnostics@1.0/manual/index.html): Crash reports, user feedback; deprecated: use built-in Diagnostics (Unity 6.2+) and `com.unity.services.user-reporting`.
- [`com.unity.services.cloud-build`](https://docs.unity3d.com/Packages/com.unity.services.cloud-build@2.1/manual/index.html): Unity Build Automation (cloud builds) integration.
