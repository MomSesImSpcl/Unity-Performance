# Division, modulo and reciprocals: cost and replacements

For `/` and `%` per element, ring indexes, modular sums, `1f / d`, `math.rcp` and `math.rsqrt` in managed and Burst loops. The nanoseconds behind the factors are from Unity 6.6 Windows x64 players on a Haswell-E core ([numbers](../../numbers/loops.md#loop-transforms)); newer cores divide faster, so the ratios shrink there. The cycle counts per core come from vendor and third-party hardware tables (latency, throughput), not from timings in Unity.

## What to write instead

- **Ring index**: `idx++; if (idx == n) idx = 0;` instead of `(idx + 1) % n` (5.5-8.4x faster; on IL2CPP MSVC turns the reset into a `cmov` chain). Power-of-two sizes with a mask need no divide on any core.
- **Modular sum**: a conditional subtract (3.4-6.5x), or a `long` reduced once after the loop (10-16x).
- **Run-time divisor**: one hardware divide per element on every backend (Burst emits a scalar `idiv` per element; x86 has no vector integer divide). Keep `/` and `%` in `int` or `uint` where the values fit: a `long` divide took about 3x as long as an `int` divide.
- **Constant divisor**: 32-bit ones become a multiply and shift on Mono and IL2CPP; Mono leaves a 64-bit constant divisor as a hardware divide (about 8x IL2CPP's time for `long / 1000`).
- **`float` by a power of two**: Mono keeps `x / 2f` as a `divsd`: write `x * 0.5f` for power-of-two divisors (identical results).
- **`float` by another loop-invariant `d`**: For other divisors, hoisting `1f / d` and multiplying changes the last bit: do it only where that is acceptable. Burst keeps the divide per element unless `FloatMode.Fast`.
- **Integer divisor that can be zero**: check it before dividing. By default IL2CPP does not throw: the division, like `int.MinValue / -1`, is undefined behaviour. Burst never checks either (x64 faults, ARM64 returns 0, and the optimizer deletes a check placed after the division) ([IL2CPP check stripping](../compiler-runtime/il2cpp-check-stripping.md)).

## Cost per core

- **x86 cores**: a float divide costs the throughput of 6-10 multiplies on big cores (Skylake-family, Zen) and 10-19 on small ones (Gracemont, Tremont, Jaguar); 256-bit division gains nothing over 128-bit on Skylake-family. 64-bit integer division is up to 4-14x slower than 32-bit on Skylake-family and 41 against 25 cycles on Zen 1 and 2 (18 against 12 on Zen 3): keep run-time-divisor `/` and `%` in `int` or `uint` where the values fit.
- **Apple cores** (M1/A14, Dougall Johnson's counter measurements): on Firestorm (P core) `sdiv`/`udiv` take 7-9 cycles at one per 2 cycles, 64-bit about as fast as 32-bit, so the x86 `int` over `long` rule gains little there; a single-precision `fdiv` (scalar or 4 lanes) takes 8 cycles at one per cycle against four multiplies per cycle, so hoisting `1f / d` saves less than on Skylake. On Icestorm (E core) integer division is not pipelined: 7 cycles fast, up to 13 (32-bit) and 21 (64-bit) in slow cases, so a run-time `% length` in a job costs more on E cores; power-of-two sizes with masks stay the portable fix.

## Reciprocal estimates

- `math.rcp` and `math.rsqrt` compile to a full divide (and square root) in the Default float mode; Burst uses hardware estimates plus a Newton step only under `FloatMode.Fast` on x64; ARMV8A kept the divide even there.
- For an estimate in Default mode, call `X86.Sse.rcp_ps`/`rsqrt_ps` or `Arm.Neon.vrecpeq_f32`/`vrsqrteq_f32` and add Newton steps (Arm estimates need two for float precision); results differ per platform, so keep them out of deterministic code.
- On Firestorm `frecpe` uses the same single unit as `fdiv`, and two Newton steps add more latency than one `fdiv`.
- Do not hand-roll the 0x5f3759df trick where a hardware square root exists.
