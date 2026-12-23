"""NUM domain: CPU emulation of shader approximations in float32 / float16 vs float64 references.

Method: every arithmetic op is computed in float64 and rounded to the target format
(float32 via struct 'f', float16 via struct 'e'; both round-to-nearest-even). float32 optionally
flushes denormals to zero (D3D FP32 rule). Transcendentals (sqrt, sin, exp2, log2, rcp) are
correctly rounded here; real GPUs may be worse (D3D: rcp/rsq/exp 2^-21 rel, sincos 8e-4 abs).
This is not a GPU measurement.
"""
import math, struct, random

INF, NAN = math.inf, math.nan
PI, HALF_PI = math.pi, math.pi / 2

def _pack(fmt, x):
    try:
        return struct.unpack(fmt, struct.pack(fmt, x))[0]
    except OverflowError:
        return math.copysign(INF, x)

def F32(x):  # float32 with FTZ (D3D FP32 rule)
    r = _pack('f', x)
    if r != 0 and abs(r) < 2.0 ** -126:
        return math.copysign(0.0, r)
    return r

def F16(x):  # float16, denormals kept (D3D/SM6.2 FP16 rule)
    return _pack('e', x)

class Ops:
    def __init__(s, R): s.R = R
    def c(s, x): return s.R(x)
    def add(s, a, b): return s.R(a + b) if not (math.isinf(a) and math.isinf(b) and a != b) else NAN
    def mul(s, a, b):
        if (a == 0 and math.isinf(b)) or (b == 0 and math.isinf(a)): return NAN
        return s.R(a * b)
    def mad(s, a, b, c): return s.add(s.mul(a, b), c) if (math.isinf(a) or math.isinf(b)) else s.R(a * b + c)
    def sqrt(s, a): return NAN if (a < 0 or a != a) else s.R(math.sqrt(a))
    def rcp(s, a):
        if a != a: return NAN
        if a == 0: return math.copysign(INF, a)
        return s.R(1.0 / a)
    def div(s, a, b):
        if a != a or b != b: return NAN
        if b == 0: return NAN if a == 0 else math.copysign(INF, a) * math.copysign(1, b)
        if math.isinf(a) and math.isinf(b): return NAN
        return s.R(a / b)
    def log2(s, a):
        if a != a or a < 0: return NAN
        if a == 0: return -INF
        if math.isinf(a): return INF
        return s.R(math.log2(a))
    def exp2(s, a):
        if a != a: return NAN
        if a == -INF: return 0.0
        try: return s.R(2.0 ** a)
        except OverflowError: return INF
    def pow(s, a, b): return s.exp2(s.mul(b, s.log2(a)))  # how HLSL pow lowers (DXC always)
    def sin(s, a): return NAN if (a != a or math.isinf(a)) else s.R(math.sin(a))
    def frac(s, a): return s.R(a - math.floor(a))
    def sat(s, a): return 0.0 if a != a else min(max(a, 0.0), 1.0)  # D3D: saturate(NaN)=0

O32, O16 = Ops(F32), Ops(F16)

def half_values(lo, hi):
    out = []
    for i in range(0x10000):
        v = struct.unpack('e', struct.pack('H', i))[0]
        if v == v and not math.isinf(v) and lo <= v <= hi: out.append(v)
    return sorted(set(out))

def f32_samples(lo, hi, n, extra=()):
    xs = [F32(lo + (hi - lo) * i / (n - 1)) for i in range(n)]
    return sorted(set(xs + [F32(e) for e in extra]))

def err_report(name, f, ref, xs, R, rel_floor=1e-30, rel_min_abs_ref=None):
    ma = mr = 0.0; xa = xr = None
    for x in xs:
        y, r = f(x), ref(x)
        if y != y or r != r: continue
        e = abs(y - r)
        if e > ma: ma, xa = e, x
        if abs(r) > rel_floor and (rel_min_abs_ref is None or abs(r) >= rel_min_abs_ref):
            er = e / abs(r)
            if er > mr: mr, xr = er, x
    # format floor: error of the exact function rounded to the format
    fl = max(abs(R(ref(x)) - ref(x)) for x in xs if ref(x) == ref(x) and not math.isinf(ref(x)))
    print(f"  {name:34s} maxabs {ma:.3e} @x={xa if xa is not None else float("nan"):<12.6g} maxrel {mr:.3e} @x={xr if xr is not None else float("nan"):<10.6g} formatfloor {fl:.1e}")
    return ma, mr

# ---------------- Unity core RP 17.7.0 approximations ----------------
def FastACosPos(o, x):
    x = abs(x)
    r = o.mad(o.mad(o.c(0.0468878), x, o.c(-0.203471)), x, o.c(1.570796))
    return o.mul(r, o.sqrt(o.add(o.c(1.0), -x)))
def FastACos(o, x):
    r = FastACosPos(o, x)
    return r if x >= 0 else o.add(o.c(PI), -r)
def FastASin(o, x): return o.add(o.c(HALF_PI), -FastACos(o, x))
def FastATanPos(o, x):
    t0 = x if x < 1.0 else o.rcp(x)
    t1 = o.mul(t0, t0)
    p = o.c(0.0872929)
    p = o.mad(p, t1, o.c(-0.301895))
    p = o.mad(p, t1, o.c(1.0))
    p = o.mul(p, t0)
    return p if x < 1.0 else o.add(o.c(HALF_PI), -p)
def FastATan(o, x):
    t0 = FastATanPos(o, abs(x)); return -t0 if x < 0.0 else t0
def FastAtan2(o, y, x):
    return o.add(FastATan(o, o.div(y, x)), o.mul(o.c(PI if y >= 0.0 else -PI), 1.0 if x < 0.0 else 0.0))
def FastSRGBToLinear(o, c):
    return o.mul(c, o.mad(c, o.mad(c, o.c(0.305306011), o.c(0.682171111)), o.c(0.012522878)))
def FastLinearToSRGB(o, c):
    return o.sat(o.mad(o.c(1.055), o.pow(abs(c), o.c(0.416666667)), o.c(-0.055)))
def srgb_to_lin(c): return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4
def lin_to_srgb(c): return c * 12.92 if c <= 0.0031308 else 1.055 * c ** (1 / 2.4) - 0.055
def FastTonemap(o, c): return o.mul(c, o.rcp(o.add(c, o.c(1.0))))
def FastTonemapInvert(o, c): return o.mul(c, o.rcp(o.add(o.c(1.0), -c)))

# ---------------- recommended / third-party approximations ----------------
def ACosP3Eberly(o, x):  # Lagarde table, Eberly P3 (respects bounds)
    a = abs(x)
    r = o.mad(o.mad(o.mad(o.c(-0.0188236), a, o.c(0.0747737)), a, o.c(-0.2125329)), a, o.c(1.570796))
    r = o.mul(r, o.sqrt(o.add(o.c(1.0), -a)))
    return r if x >= 0 else o.add(o.c(PI), -r)
def ACosP1Eberly(o, x):
    a = abs(x)
    r = o.mul(o.mad(o.c(-0.1565827), a, o.c(1.570796)), o.sqrt(o.add(o.c(1.0), -a)))
    return r if x >= 0 else o.add(o.c(PI), -r)
def acosFast4_Drobot(o, x):
    a = abs(x); a2 = o.mul(a, a); a3 = o.mul(a2, a)
    s = o.mad(o.c(-0.2121144), a, o.c(1.5707288))
    s = o.mad(o.c(0.0742610), a2, s)
    s = o.mad(o.c(-0.0187293), a3, s)
    s = o.mul(s, o.sqrt(o.add(o.c(1.0), -a)))
    return s if x >= 0 else o.add(o.c(PI), -s)
def atanFast4_Drobot(o, x):
    return o.mul(x, o.add(o.mad(o.c(-0.1784), abs(x), o.mul(o.c(-0.0663), o.mul(x, x))), o.c(1.0301)))

def asint(x): return struct.unpack('<i', struct.pack('<f', x))[0]
def asfloat_i(i): return struct.unpack('<f', struct.pack('<i', ((i + 2**31) % 2**32) - 2**31))[0]
def rsqNR0(x): return asfloat_i(0x5f3759df - (asint(x) >> 1))
def rsqNR(o, x, k, steps):
    y = asfloat_i(k - (asint(x) >> 1)); xh = o.mul(o.c(0.5), x)
    for _ in range(steps): y = o.mul(y, o.mad(-xh, o.mul(y, y), o.c(1.5)))
    return y
def sqrtNR0(x): return asfloat_i(0x1FBD1DF5 + (asint(x) >> 1))
def rcpNR(o, x, k, steps):
    y = asfloat_i(k - asint(x))
    for _ in range(steps): y = o.mul(y, o.mad(-y, x, o.c(2.0)))
    return y

# ---------------- hashes ----------------
M = 0xFFFFFFFF
def pcg(v):
    s = (v * 747796405 + 2891336453) & M
    w = (((s >> ((s >> 28) + 4)) ^ s) * 277803737) & M
    return ((w >> 22) ^ w) & M
def pcg3d(x, y, z):
    x = (x * 1664525 + 1013904223) & M; y = (y * 1664525 + 1013904223) & M; z = (z * 1664525 + 1013904223) & M
    x = (x + y * z) & M; y = (y + z * x) & M; z = (z + x * y) & M
    x ^= x >> 16; y ^= y >> 16; z ^= z >> 16
    x = (x + y * z) & M; y = (y + z * x) & M; z = (z + x * y) & M
    return x, y, z
def unity_hash_u(s):  # Random.hlsl Hash() before the float conversion
    s ^= 2747636419; s = (s * 2654435769) & M; s ^= s >> 16; s = (s * 2654435769) & M; s ^= s >> 16
    return (s * 2654435769) & M
def jenkins(x):
    x = (x + (x << 10)) & M; x ^= x >> 6; x = (x + (x << 3)) & M; x ^= x >> 11; return (x + (x << 15)) & M
def xorshift1(x):
    x ^= (x << 13) & M; x ^= x >> 17; x ^= (x << 5) & M; return x

def avalanche(h, n=1500, seed=1):
    rnd = random.Random(seed); tot = 0; worst = 0.0
    cnt = [[0] * 32 for _ in range(32)]
    for _ in range(n):
        v = rnd.getrandbits(32); hv = h(v)
        for b in range(32):
            d = hv ^ h(v ^ (1 << b)); tot += bin(d).count('1')
            for o in range(32):
                if d >> o & 1: cnt[b][o] += 1
    for b in range(32):
        for o in range(32): worst = max(worst, abs(cnt[b][o] / n - 0.5))
    low = max(abs(cnt[b][o] / n - 0.5) for b in range(16) for o in range(32))  # input bits 0-15 (pixel-coord-like)
    return tot / (n * 32 * 32), worst, low

def Atan2Robust(o, y, x):  # recommended: octant reduction, min/max ratio, sign from y
    ax, ay = abs(x), abs(y)
    mx = max(ax, ay); mn = min(ax, ay)
    t = o.mul(mn, o.rcp(max(mx, 1e-30)))
    t2 = o.mul(t, t)
    p = o.mul(o.mad(o.mad(o.c(0.0872929), t2, o.c(-0.301895)), t2, o.c(1.0)), t)
    if ay > ax: p = o.add(o.c(HALF_PI), -p)
    if x < 0 or (x == 0 and math.copysign(1, x) < 0): p = o.add(o.c(PI), -p)  # HLSL: asuint(x) >> 31
    return math.copysign(p, y)

def main():
    print("== 1. Unity FastACos / FastASin (Common.hlsl), input [-1,1] ==")
    for tag, o, R, xs in (("f32", O32, F32, f32_samples(-1, 1, 200001, [1 - 2**-24, -1 + 2**-24])),
                          ("f16", O16, F16, half_values(-1, 1))):
        print(f" [{tag}] n={len(xs)}")
        err_report("Unity FastACos", lambda x: FastACos(o, x), math.acos, xs, R)
        err_report("Unity FastASin", lambda x: FastASin(o, x), math.asin, xs, R, rel_min_abs_ref=1e-3)
        err_report("Lagarde/Eberly P1 acos (12 FR)", lambda x: ACosP1Eberly(o, x), math.acos, xs, R)
        err_report("Lagarde/Eberly P3 acos (16 FR)", lambda x: ACosP3Eberly(o, x), math.acos, xs, R)
        err_report("Drobot acosFast4 (A&S 4.4.45)", lambda x: acosFast4_Drobot(o, x), math.acos, xs, R)
    o = O32
    print("  specials FastACos f32:", {x: FastACos(o, x) for x in (1.0, -1.0, 0.0, -0.0, F32(1 + 2**-23), NAN)})
    print("  acos(1)->", FastACos(o, 1.0), " FastASin(0)->", FastASin(o, 0.0), "(exact 0)")

    print("== 2. Unity FastATan / FastAtan2 ==")
    xs32 = sorted(set([F32(s * 10 ** (e / 2000)) for s in (1, -1) for e in range(-12000, 12001)] + [0.0]))
    for tag, o, R, xs in (("f32", O32, F32, xs32), ("f16", O16, F16, half_values(-65504, 65504))):
        print(f" [{tag}] n={len(xs)}")
        err_report("Unity FastATan", lambda x: FastATan(o, x), math.atan, xs, R, rel_min_abs_ref=1e-6)
    xs = f32_samples(-1, 1, 200001)
    err_report("Drobot atanFast4 [-1,1] f32", lambda x: atanFast4_Drobot(O32, x), math.atan, xs, F32)
    o = O32
    ma = 0.0
    for i in range(20000):
        t = -PI + 2 * PI * i / 19999
        for rad in (1e-3, 1.0, 1e3):
            y, x = F32(rad * math.sin(t)), F32(rad * math.cos(t))
            e = abs(FastAtan2(o, y, x) - math.atan2(y, x))
            if e == e: ma = max(ma, min(e, abs(e - 2 * PI)))
    print(f"  Unity FastAtan2 f32 max abs err over circle (r=1e-3,1,1e3): {ma:.3e}")
    mb = 0.0
    for i in range(20000):
        t = -PI + 2 * PI * i / 19999
        for rad in (1e-3, 1.0, 1e3):
            y, x = F32(rad * math.sin(t)), F32(rad * math.cos(t))
            e = abs(Atan2Robust(o, y, x) - math.atan2(y, x)); mb = max(mb, min(e, abs(e - 2 * PI)))
    print(f"  Atan2Robust (octant-reduced, same poly) f32 max abs err over circle: {mb:.3e}")
    for y, x in ((0.0, 0.0), (1.0, 0.0), (1.0, -0.0), (-1.0, -0.0), (0.0, -1.0), (-0.0, -1.0), (1.0, INF), (INF, INF)):
        print(f"   FastAtan2({y},{x}) = {FastAtan2(o, y, x):+.6f}  robust = {Atan2Robust(o, y, x):+.6f}  atan2 = {math.atan2(y, x):+.6f}")

    print("== 3. Unity FastSRGBToLinear / FastLinearToSRGB (Color.hlsl) ==")
    for tag, o, R, xs in (("f32", O32, F32, f32_samples(0, 1, 100001)), ("f16", O16, F16, half_values(0, 1))):
        f = lambda c: FastSRGBToLinear(o, c)
        print(f" [{tag}]")
        err_report("FastSRGBToLinear all [0,1]", f, srgb_to_lin, xs, R)
        err_report("FastSRGBToLinear c>=0.04045", f, srgb_to_lin, [x for x in xs if x >= 0.04045], R)
        codes = max(abs(lin_to_srgb(max(f(c), 0)) - c) * 255 for c in xs)
        print(f"   max error expressed in 8-bit sRGB codes: {codes:.2f}")
        bad = sum(1 for k in range(256) if round(lin_to_srgb(max(f(R(k / 255)), 0)) * 255) != k)
        print(f"   8-bit codes not round-tripping (fast decode, exact re-encode): {bad}/256")
        g = lambda c: FastLinearToSRGB(o, c)
        xl = xs
        e8 = max(abs(g(c) - lin_to_srgb(c)) * 255 for c in xl)
        cw = max(xl, key=lambda c: abs(g(c) - lin_to_srgb(c)))
        print(f"   FastLinearToSRGB max error {e8:.2f} 8-bit codes at c={cw:.6g}")
        bad = sum(1 for k in range(256) if round(g(R(srgb_to_lin(k / 255))) * 255) != k)
        print(f"   8-bit sRGB codes changed by FastLinearToSRGB(exact decode): {bad}/256")
        rt = max(abs(lin_to_srgb(max(f(g(c)), 0)) - lin_to_srgb(c)) * 255 for c in xl)
        print(f"   fast encode then fast decode (UberPost LDR LUT path) max error {rt:.2f} 8-bit codes")
    print("   FastSRGBToLinear(1)=", FastSRGBToLinear(O32, 1.0), " (2.0)=", FastSRGBToLinear(O32, 2.0), "exact", srgb_to_lin(2.0))

    print("== 4. FastTonemap round trip ==")
    for tag, o in (("f32", O32), ("f16", O16)):
        lim = None
        for c in [2 ** (e / 8) for e in range(-40, 8 * 17)]:
            c = o.c(c)
            if c > 65504 and tag == "f16": break
            r = FastTonemapInvert(o, FastTonemap(o, c))
            if not (r == r and abs(r - c) / c < 0.01): lim = c; break
        print(f"  [{tag}] first c where invert(tonemap(c)) is off by >1%: {lim}")
    print("  f16 FastTonemap(65504)=", FastTonemap(O16, 65504.0), " Invert(1.0)=", FastTonemapInvert(O16, 1.0))

    print("== 5. Hash outputs and float conversion ==")
    n1 = sum(1 for s in range(2**32 - 4096, 2**32) if F32(float(s)) * 2.0**-32 >= 1.0)
    print(f"  Random.hlsl Hash(): uint values whose float(s)*2^-32 == 1.0 under RNE utof: {n1} of 2^32")
    print(f"  ConstructFloat max = {asfloat_i(0x3FFFFFFF) - 1.0!r} (1 - 2^-23 = {1 - 2**-23!r})")
    for name, h in (("pcg (JCGT/O'Neill)", pcg), ("Unity Hash() uint part", unity_hash_u),
                    ("Unity JenkinsHash (1 round)", jenkins), ("xorshift32 single step", xorshift1),
                    ("pcg3d .x (y=z=0)", lambda v: pcg3d(v, 0, 0)[0])):
        m, w, lo = avalanche(h)
        print(f"  avalanche {name:28s} mean flip prob {m:.3f} (ideal 0.5) worst bit-pair bias {w:.3f}, input bits 0-15 only {lo:.3f}")
    # sin hash sensitivity: unfused vs fused dot, and 1-ulp sin perturbation
    o = O32; a, b, k = F32(12.9898), F32(78.233), F32(43758.5453)
    for span, off in ((256, 0), (256, 4096)):
        d1 = d2 = 0; n = 0
        for px in range(off, off + span, 3):
            for py in range(off, off + span, 3):
                x, y = float(px) + 0.5, float(py) + 0.5
                dun = o.add(o.mul(x, a), o.mul(y, b)); dfu = o.R(x * a + o.mul(y, b))
                h1 = o.frac(o.mul(o.sin(dun), k)); h2 = o.frac(o.mul(o.sin(dfu), k))
                s = o.sin(dun); s2 = struct.unpack('f', struct.pack('i', asint(s) + 1))[0]
                h3 = o.frac(o.mul(s2, k)); n += 1
                d1 += abs(h1 - h2) > 0.01; d2 += abs(h1 - h3) > 0.001
        print(f"  sin-hash coords {off}..{off+span}: outputs changed >0.01 by fused-vs-unfused dot: {100*d1/n:.1f}%;"
              f" changed >0.001 by 1-ulp sin difference: {100*d2/n:.1f}%")

    print("== 6. Cancellation: 1 - NoH^2 vs |n x h|^2 (Filament D_GGX mediump form) ==")
    rnd = random.Random(7)
    for tag, o, R in (("f16", O16, F16), ("f32", O32, F32)):
        for th in (1e-3, 1e-2, 0.05, 0.2):
            e1 = e2 = eD1 = eD2 = 0.0; cnt = 0
            for _ in range(400):
                n = [rnd.gauss(0, 1) for _ in range(3)]; L = math.sqrt(sum(c * c for c in n)); n = [c / L for c in n]
                t = [rnd.gauss(0, 1) for _ in range(3)]; d = sum(p * q for p, q in zip(t, n)); t = [p - d * q for p, q in zip(t, n)]
                L = math.sqrt(sum(c * c for c in t)); t = [c / L for c in t]
                h = [math.cos(th) * p + math.sin(th) * q for p, q in zip(n, t)]
                nr = [R(c) for c in n]; hr = [R(c) for c in h]
                noh = o.mad(nr[2], hr[2], o.mad(nr[1], hr[1], o.mul(nr[0], hr[0])))
                s_a = o.add(o.c(1.0), -o.mul(noh, noh))
                cx = [o.add(o.mul(nr[1], hr[2]), -o.mul(nr[2], hr[1])), o.add(o.mul(nr[2], hr[0]), -o.mul(nr[0], hr[2])),
                      o.add(o.mul(nr[0], hr[1]), -o.mul(nr[1], hr[0]))]
                s_b = o.mad(cx[2], cx[2], o.mad(cx[1], cx[1], o.mul(cx[0], cx[0])))
                ex = math.sin(th) ** 2
                e1 = max(e1, abs(s_a - ex) / ex); e2 = max(e2, abs(s_b - ex) / ex)
                rough = o.c(0.089 ** 2)  # alpha at Filament's mediump min perceptual roughness
                def D(oneminus):
                    a_ = o.mul(noh, rough); kk = o.div(rough, o.mad(a_, a_, oneminus)); return min(o.mul(o.mul(kk, kk), o.c(1 / PI)), 65504.0)
                Dex = (0.089 ** 2 / (ex + (math.cos(th) * 0.089 ** 2) ** 2)) ** 2 / PI
                eD1 = max(eD1, abs(D(s_a) - Dex) / Dex); eD2 = max(eD2, abs(D(s_b) - Dex) / Dex)
            print(f"  [{tag}] theta={th:<6} max rel err sin^2: 1-NoH^2 {e1:9.3e} | cross {e2:9.3e} ;"
                  f" D_GGX(r=0.089) rel err: {eD1:9.3e} | {eD2:9.3e}")

    print("== 7. fp16 / fp32 range and precision facts ==")
    print(f"  half max {F16(65504.0)}, 65520 -> {F16(65520.0)}, min normal {2**-14:.4e}, min subnormal {2**-24:.4e}, ulp(1) {2**-10:.4e}")
    print(f"  half 2049 -> {F16(2049.0)} (integers exact to 2048)")
    for W in (256, 1024, 2048, 4096):
        print(f"   uv in [0.5,1) half ulp = {2**-11:.2e} = {W * 2**-11:.3f} texels of a {W}-wide texture")
    v = [O16.c(300.0), 0.0, 0.0]; dd = O16.mul(v[0], v[0])
    print(f"  half dot(v,v) for |v|=300: {dd}; rsqrt -> {O16.rcp(O16.sqrt(dd))}; normalize -> {O16.mul(v[0], O16.rcp(O16.sqrt(dd)))}")
    print(f"  half 255.9^2 = {O16.mul(O16.c(255.9), O16.c(255.9))}, 256^2 = {O16.mul(256.0, 256.0)}")
    print(f"  exp overflow: half exp(x) at x>{math.log(65504):.3f}, exp2 at x>{math.log2(65504):.3f}; f32 exp at x>{math.log(3.4028235e38):.2f}")
    print(f"  f32 FTZ underflow: exp(x)->0 for x<{math.log(2**-126):.2f}; exp2(x)->0 for x<-126")
    print(f"  roughness: perceptual r with r^4 >= HALF_MIN(6.10e-5): r >= {(2**-14) ** 0.25:.4f}; Unity HALF_MIN_SQRT={2**-7}")
    for t in (60, 1000, 3600, 86400, 604800):
        print(f"   time t={t:>7}s: f32 ulp {math.ulp(F32(float(t))) / 2**29 if False else 2.0**(math.floor(math.log2(t)) - 23):.2e}s"
              f"  f16 ulp {2.0**(math.floor(math.log2(t)) - 10) if t < 65504 else INF:.3g}s")
    o = O32
    for t0 in (1e2, 1e3, 1e4, 1e5, 1e6):
        f = o.c(3.3)  # Hz
        ea = eb = eq = 0.0
        for j in range(200):
            t = t0 * (1 + j * 0.00137) + 0.123
            tt = F32(t)
            a = o.sin(o.mul(o.mul(tt, o.c(2 * PI)), f))       # sin(t * 2pi * f)
            b = o.sin(o.mul(o.frac(o.mul(tt, f)), o.c(2 * PI)))  # sin(frac(t*f) * 2pi)
            exq = math.sin(2 * PI * f * tt)                   # exact math on the float32 time value
            ea = max(ea, abs(a - exq)); eb = max(eb, abs(b - exq)); eq = max(eq, abs(exq - math.sin(2 * PI * f * t)))
        print(f"   sin(2pi f t) f=3.3Hz t~{t0:.0e}s: max |err| vs exact-on-f32-t: naive {ea:.2e}, frac-wrapped {eb:.2e};"
              f" error from storing t as f32 alone {eq:.2e}")
    for p in (1e2, 1e3, 1e4, 1e5, 1e6):
        print(f"   noise input |p|={p:.0e}: f32 spacing {2.0**(math.floor(math.log2(p)) - 23):.2e} -> {1/2.0**(math.floor(math.log2(p)) - 23):.0f} distinct frac values per unit cell")

    print("== 8. pow in half: exp2(y*log2 x) vs repeated squaring, y=64 ==")
    xs = [x for x in half_values(0.5, 1.0) if x < 1.0]
    e_pow = e_sq = 0.0
    for x in xs:
        ex = x ** 64
        if ex < 2**-14: continue
        p = O16.pow(x, 64.0); s = x
        for _ in range(6): s = O16.mul(s, s)
        e_pow = max(e_pow, abs(p - ex) / ex); e_sq = max(e_sq, abs(s - ex) / ex)
    print(f"  f16 max rel err pow(x,64): exp2/log2 {e_pow:.3e}; 6 squarings {e_sq:.3e} (x in [0.5,1), result normal)")
    xs = f32_samples(0.5, 0.999, 20001)
    e_pow = e_sq = 0.0
    for x in xs:
        ex = x ** 64
        p = O32.pow(x, 64.0); s = x
        for _ in range(6): s = O32.mul(s, s)
        e_pow = max(e_pow, abs(p - ex) / ex); e_sq = max(e_sq, abs(s - ex) / ex)
    print(f"  f32 max rel err pow(x,64): exp2/log2 {e_pow:.3e}; 6 squarings {e_sq:.3e} (correctly rounded log2/exp2 assumed)")
    print(f"  pow(0,0) via exp2(0*log2 0) = {O32.pow(0.0, 0.0)}; pow(-2,2) = {O32.pow(-2.0, 2.0)}; pow(0,3) = {O32.pow(0.0, 3.0)}")

    print("== 9. smooth min (IQ) ==")
    def smin_quad(a, b, k):
        h = max(k - abs(a - b), 0.0) / k; return min(a, b) - h * h * k * 0.25
    def smin_cubic(a, b, k):
        h = max(k - abs(a - b), 0.0) / k; return min(a, b) - h * h * h * k / 6.0
    md_q = max(min(a, b) - smin_quad(a, b, 1.0) for a in [i / 100 for i in range(-300, 301)] for b in (0.0,))
    md_c = max(min(a, b) - smin_cubic(a, b, 1.0) for a in [i / 100 for i in range(-300, 301)] for b in (0.0,))
    print(f"  max(min - smin) with k=1: quadratic {md_q:.4f} (k/4), cubic {md_c:.4f} (k/6)")
    for tag, o in (("f32-FTZ", O32), ("f16", O16)):
        for a, b, k in ((1.0, 1.2, 0.1), (5.0, 5.5, 0.1), (13.0, 13.0, 0.1), (3.0, 3.0, 0.1)):
            a_, b_, k_ = o.c(a), o.c(b), o.c(k)
            r = o.add(o.exp2(-o.div(a_, k_)), o.exp2(-o.div(b_, k_)))
            naive = -o.mul(k_, o.log2(r))
            m = min(a_, b_)
            r2 = o.add(o.exp2(o.div(o.add(m, -a_), k_)), o.exp2(o.div(o.add(m, -b_), k_)))
            stable = o.add(m, -o.mul(k_, o.log2(r2)))
            ex = min(a, b) - k * math.log2(2 ** ((min(a, b) - a) / k) + 2 ** ((min(a, b) - b) / k))
            print(f"   [{tag}] exp smin a={a} b={b} k={k}: naive {naive:.5g}  stable {stable:.5g}  exact {ex:.5g}")

    print("== 10. Drobot ShaderFastLibs bit-trick rcp/rsqrt/sqrt (f32), x in [2^-20, 2^20] ==")
    xs = [F32(2 ** (e / 1000)) for e in range(-20000, 20001)]
    def rel(f, ref):
        return max(abs(f(x) - ref(x)) / ref(x) for x in xs)
    print(f"  fastRcpSqrtNR0 {rel(rsqNR0, lambda x: x**-0.5):.3e} (stated ~3.4e-2)")
    print(f"  fastRcpSqrtNR1 {rel(lambda x: rsqNR(O32, x, 0x5F375A86, 1), lambda x: x**-0.5):.3e} (stated ~2e-3)")
    print(f"  fastRcpSqrtNR2 {rel(lambda x: rsqNR(O32, x, 0x5F375A86, 2), lambda x: x**-0.5):.3e} (stated ~4.6e-6)")
    print(f"  fastSqrtNR0    {rel(sqrtNR0, math.sqrt):.3e} (stated <7e-3)")
    mean = lambda f, ref: sum(abs(f(x) - ref(x)) / ref(x) for x in xs) / len(xs)
    print(f"   mean rel err: rcpNR0 {mean(lambda x: rcpNR(O32, x, 0x7EF311C2, 0), lambda x: 1/x):.3e}, sqrtNR0 {mean(sqrtNR0, math.sqrt):.3e},"
          f" rsqNR0 {mean(rsqNR0, lambda x: x**-0.5):.3e}")
    print(f"  fastRcpNR0     {rel(lambda x: rcpNR(O32, x, 0x7EF311C2, 0), lambda x: 1/x):.3e} (stated <4e-3)")
    print(f"  fastRcpNR1     {rel(lambda x: rcpNR(O32, x, 0x7EF311C3, 1), lambda x: 1/x):.3e} (stated <2e-4)")
    print(f"  fastRcpNR2     {rel(lambda x: rcpNR(O32, x, 0x7EF312AC, 2), lambda x: 1/x):.3e} (stated <5e-7)")
    for x in (0.0, -1.0, INF, 2.0**-130, NAN):
        print(f"   x={x!r:>10}: rsqNR0 {rsqNR0(x):.4g}  sqrtNR0 {sqrtNR0(x):.4g}  rcpNR0 {rcpNR(O32, x, 0x7EF311C2, 0):.4g}"
              f"  (exact rsqrt {'inf' if x == 0 else (x**-0.5 if x == x and x > 0 else 'nan')})")

if __name__ == "__main__":
    main()
