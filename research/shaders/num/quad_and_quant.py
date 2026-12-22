"""E2 add-on: (1) QuadReadAcrossX emulation via ddx_fine: left + (right-left) vs right, float32.
(2) manual UNORM8 quantization: truncation uint(x*255) vs round uint(x*255+0.5)."""
import random, math
from num_check import F32, F16
rnd = random.Random(3)
for name, gen in (("same magnitude [0,1)", lambda: (rnd.random(), rnd.random())),
                  ("mixed magnitude 1e-3..1e3", lambda: (10**rnd.uniform(-3, 3), 10**rnd.uniform(-3, 3))),
                  ("signed large-small", lambda: (rnd.uniform(-1e4, 1e4), rnd.uniform(-1, 1)))):
    worst = 0.0; exact = 0; n = 100000
    for _ in range(n):
        a, b = map(F32, gen())
        d = F32(b - a); r = F32(a + d)
        if r == b: exact += 1
        else: worst = max(worst, abs(r - b) / max(abs(a), abs(b)))
    print(f"quad read via ddx_fine, {name}: exact {100*exact/n:.1f}%, worst error {worst:.2e} x max(|a|,|b|)")
# quantization
xs = [i / 100000 for i in range(100001)]
et = max(abs(int(F32(x * 255)) / 255 - x) for x in xs)
er = max(abs(int(F32(x * 255 + 0.5)) / 255 - x) for x in xs)
mt = sum(int(F32(x * 255)) / 255 - x for x in xs) / len(xs)
mr = sum(int(F32(x * 255 + 0.5)) / 255 - x for x in xs) / len(xs)
print(f"UNORM8 manual: truncation max err {et*255:.3f} LSB mean bias {mt*255:+.3f} LSB; round max {er*255:.3f} LSB bias {mr*255:+.3f} LSB")
print("uint(1.0*255) =", int(F32(1.0 * 255)), " uint(0.99999994*255) =", int(F32(F32(0.99999994) * 255)))
