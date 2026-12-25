# How bright must a lamp be: intensity, range and cone of Point and Spot lights

Unity 6.7 / URP 17.7, 3D, light falloff Inverse Squared (default). URP lights have no unit; a sun of intensity 1 that shines straight on a surface shows exactly the color of its material.

**Intensity = wanted brightness × distance². Range = 2 × distance** (then × 1.14, because the range limit takes a little). Distance is the way from the lamp to the floor, wall or table it is meant for. Point and Spot use the same numbers.

| Distance | Intensity for "as bright as a sun of 1" | A new lamp (intensity 1) gives |
| --- | --- | --- |
| 0.5 m | 0.3 | 400 % |
| 1 m | 1.1 | 100 % |
| 2 m | 4.6 | 25 % |
| 3 m | 10 | 11 % |
| 5 m | 28 | 3.5 % |
| 8 m | 73 | 0.5 % |

`light.Lamp(..., brightness, at)` of [LightLook](light-from-a-wish.md) does this for you.

## Brightness to start with
Without a bake. With one the ambient light is only the color outside: [any room](baked-room.md).
| Place | Main lamps | Everything else |
| --- | --- | --- |
| Shop, hospital, office | 1 to 2.5 | ambient light in the same tone, nearly as bright as the lamps |
| Living room, restaurant | 1 to 1.5 | ambient about a quarter |
| Tavern, candle light | fire 1.5, lanterns 0.7, candles 1.2 on their own table | dark ambient, 5 to 8 % |
| Street at night | 0.9 below each lamp | moon 0.2 |
| Horror, dungeon | 1 to 2.5 in one place | almost nothing, but never pure black |

A dark scene with exposure +0.3 to +1 looks better than lamps of 10 times the brightness: these burn out next to the lamp first.

## Area light: window, gate, ceiling panel (only in a [bake](baked-room.md))
Intensity = brightness × 3.1 × distance² / (width × height in m), measured straight in front of it. Seen as good: window 1.2 × 1.2 m on a sunny day 40, half open gate 3.9 × 1.65 m in the early morning 14, moonlit window 2 × 2.7 m 0.55, panel 1.2 × 0.3 m 34.

## Range
It only cuts the edge; it does not make the light brighter or the pool wider. At half the range 88 % is left, at 80 % only 35 %. A longer range costs more and shines through more walls. Only one or two lamps in a large room: let them reach the far wall, `light.Lamp(...).range = 10f;`, else the room ends in the dark.

## Size of a Spot pool
Radius = distance × tan(angle / 2). Per meter: 30° 0.27, 60° 0.58, 90° 1, 120° 1.73. A new Spot (30°) 3 m above the floor lights a circle of only 0.8 m radius: use 80 to 120° for a ceiling lamp. Inner angle near the outer one = hard theatre edge, half of it = soft pool.

## White spot on the wall or ceiling next to a lamp
There is no lower limit: at 0.1 m a lamp is 100 times as bright as at 1 m. Keep the light at least 0.3 m away from walls, ceiling and its own mesh, or light the wall with a Spot that points away from it. Turn Cast Shadows off on the lamp's own glass, grip and hook, else it blocks its light or throws a black flag. A lamp close to smooth paint leaves a burnt highlight: light that surface with a small baked `Area`, which leaves none.

## Color
Set a temperature for real lamps: candle 1900 K, fire 2200 K, bulb 2700 K, shop 4000 K, daylight 6500 K, moon #8FB0FF. Below 2200 K wood and skin turn orange: use less saturation or a cooler white balance (−10).

## Lamps are much too bright after a project upgrade
Old Built-in projects can keep Light Falloff Mode Quadratic (Project Settings > Graphics): there 5 m needs 7, not 28. Set Inverse Squared for new work, then set the lamps again.
