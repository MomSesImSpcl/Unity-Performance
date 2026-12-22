"""E2 add-on: Unity Hashes.hlsl Hash_Tchou_2_1_uint avalanche and float output range."""
import num_check as n
M = 0xFFFFFFFF
def tchou21(x, y):
    y ^= 1103515245; x = (x + y) & M; x = (x * y) & M; x ^= x >> 5; return (x * 0x27d4eb2d) & M
print("Tchou_2_1 vary x (y=7):", ['%.3f' % v for v in n.avalanche(lambda v: tchou21(v, 7))])
print("Tchou_2_1 vary y (x=7):", ['%.3f' % v for v in n.avalanche(lambda v: tchou21(7, v))])
print("pcg nested vary x     :", ['%.3f' % v for v in n.avalanche(lambda v: n.pcg((v + n.pcg(7)) & M))])
print("float out max = (2^24-1)/(2^24-1) =", ((0xFFFFFFFF >> 8) * (1.0 / float(0x00ffffff))))
# collisions of the _half variant: integer coords above 2048 collapse in half
xs = set(int(round(n.F16(float(i)))) for i in range(2048, 4096))
print("distinct half-rounded integer coords in [2048,4096):", len(xs), "of 2048")
