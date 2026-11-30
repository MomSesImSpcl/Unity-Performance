## §3 Bugly / CrashSight: integration essentials (Unity)

Positioning: Bugly (free, China) and CrashSight (the commercial edition from the same lineage, for multi-platform, console, and overseas titles) share one remediation methodology. Capabilities: native crashes, C# exceptions, ANR, native OOM monitoring, and memory information at the crash site (PSS/VSS/VRAM/Footprint).

**Three hard rules for integration:**

1. **No symbol files uploaded = the reports are garbage.** IL2CPP's `libil2cpp.sym.so` sits under `Temp/StagingArea` in the build directory, and **every release build must archive and upload it** (the same goes for Android .so mappings and iOS dSYMs). For beta builds, set Player Settings' IL2CPP Stacktrace Information to "Method Name, File Name and Line Number" (for release builds, weigh build size against symbolication precision). Without symbols, a native crash stack is a string of addresses and C# line numbers can't be recovered.
2. **Uncaught C# exceptions must be registered for reporting** (through the SDK's log/exception callback). Under IL2CPP, C# exceptions usually **don't crash the app**, so nobody deals with them — but the logic is already broken (unresponsive buttons and corrupted data are both this). Treat the C# exception rate as its own metric with a target of zero.
3. **Tag the reports**: send version, channel, scene ID, and gameplay phase as custom keys. Untagged crashes can only be aggregated by stack; with tags you can answer "was it the new mode?" and "is it a specific device?"
