# Triangulation and mesh refinement: Delaunay, polygons, constraint edges, holes

For turning point sets or outlines into triangles at runtime: terrain and caves, destructible or cut shapes, drawn polygons. Measured in 6000.7.1f1 Windows x64 IL2CPP Master and CoreCLR players on an i7-5930K, one thread, `double` coordinates, input validation off.

- **The pick: [BurstTriangulator](https://github.com/andywiecko/BurstTriangulator)** (MIT, 3.10.1), for point sets with and without constraint edges. It allocates no managed memory, runs equally fast on both backends and scales almost linearly: 0.27 ms for 1,000 uniform random points, 3.5 ms for 10,000, 48-52 ms for 100,000; a closed ring of constraint edges added 3-9%. A managed Delaunay library took 1.2-2.9x as long and left 0.17-34 MB of garbage per call.
- **Refinement is quadratic**: with `RefineMesh` (maximum area, minimum angle) every inserted point walks arrays that hold the whole mesh, so 428 output vertices took 1.65 ms, 3,978 took 122 ms and 38,448 took 11.9 s. Keep refined output to a few hundred vertices at runtime, or refine offline and ship the mesh.
- `Triangulator<T>` also takes `float2` and `int2`, holes and other options, and can be scheduled as a job so the main thread does not wait (none of these timed).

Turning the result into a `Mesh`: [procedural mesh routes](jobs-engine-apis.md#procedural-meshes).
