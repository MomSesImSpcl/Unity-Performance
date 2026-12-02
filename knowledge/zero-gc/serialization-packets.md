## §5 Serialization and network packets (an all-Span pipeline)

- **Receiving**: read directly from `ReadOnlySpan<byte>` slices (the `BinaryPrimitives.ReadInt32LittleEndian` family), and map structured data straight onto structs with `MemoryMarshal.Cast/Read` — **zero copy, zero parse**. **Sending**: write directly into `IBufferWriter<byte>` or a pooled buffer.
- Don't want to hand-write the reader/writer → MemoryPack (zero encoding, see [library selection table](library-selection.md)). **JSON and reflection-based serialization are banned on hot paths** (every parse is an allocation storm). Config tables use a binary format decoded once at load into struct arrays.
- Packet-reassembly buffers and resend queues are all ring buffers; `byte[]` exists only inside pools.
