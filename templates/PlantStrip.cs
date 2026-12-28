using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

/// <summary>All plants of one stretch of ground as one mesh: one renderer and one draw call, no object per plant.</summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public sealed class PlantStrip : MonoBehaviour
{
    private const int Rows = 4;                                    // quads per plant, one above the other: enough for a round bend
    private const int MostPlants = ushort.MaxValue / (2 * (Rows + 1));

    [SerializeField, Tooltip("Upright pictures of one sheet, the texture of the material.")] private Sprite[] _sprites;
    [SerializeField] private float _length = 16;
    [SerializeField, Range(1, MostPlants)] private int _count = 200;
    [SerializeField] private int _seed = 1;
    [SerializeField, Tooltip("Behind or in front of the characters.")] private int _orderInLayer;

    private Mesh _mesh;

    private void Awake()
    {
        var random = new Random(_seed);
        var roots = new Vector2[_count];
        for (int i = 0; i < _count; i++) roots[i] = new Vector2((float)random.NextDouble() * _length, 0);
        _mesh = Build(_sprites, roots, random);
        GetComponent<MeshFilter>().sharedMesh = _mesh;
        GetComponent<MeshRenderer>().sortingOrder = _orderInLayer;
    }

    private void OnDestroy() => Destroy(_mesh);

    /// <summary>Roots in the space of the strip; on uneven ground each has its own height.</summary>
    public static Mesh Build(Sprite[] sprites, ReadOnlySpan<Vector2> roots, Random random)
    {
        int corners = roots.Length * 2 * (Rows + 1);
        if (corners > ushort.MaxValue) throw new ArgumentException($"at most {MostPlants} plants per strip", nameof(roots));
        var positions = new List<Vector3>(corners);
        var uvs = new List<Vector2>(corners);
        var plants = new List<Vector4>(corners);                   // root x, root y, height, own phase of the wind
        var triangles = new List<ushort>(roots.Length * 6 * Rows);
        float tallest = 0;
        foreach (Vector2 root in roots)
        {
            Sprite sprite = sprites[random.Next(sprites.Length)];
            Rect rect = sprite.textureRect;
            Vector2 texel = sprite.texture.texelSize;
            bool mirrored = random.Next(2) == 0;
            float size = 0.8f + 0.4f * (float)random.NextDouble();
            float width = rect.width / sprite.pixelsPerUnit * size, height = rect.height / sprite.pixelsPerUnit * size;
            var plant = new Vector4(root.x, root.y, height, (float)random.NextDouble());
            tallest = Mathf.Max(tallest, height);
            for (int row = 0; row <= Rows; row++)
                for (int side = 0; side < 2; side++)
                {
                    if (row < Rows && side == 0)
                    {
                        int a = positions.Count;
                        triangles.Add((ushort)a); triangles.Add((ushort)(a + 2)); triangles.Add((ushort)(a + 1));
                        triangles.Add((ushort)(a + 1)); triangles.Add((ushort)(a + 2)); triangles.Add((ushort)(a + 3));
                    }
                    float up = row / (float)Rows;
                    positions.Add(new Vector3(root.x + (side - 0.5f) * width, root.y + up * height, 0));
                    uvs.Add(Vector2.Scale(new Vector2(mirrored ? rect.xMax - side * rect.width : rect.xMin + side * rect.width, rect.yMin + up * rect.height), texel));
                    plants.Add(plant);
                }
        }
        var mesh = new Mesh { name = "Plants" };
        mesh.SetVertices(positions);
        mesh.SetUVs(0, uvs);
        mesh.SetUVs(1, plants);
        mesh.SetTriangles(triangles, 0);
        Bounds bounds = mesh.bounds;
        bounds.Expand(2 * tallest);                                // a bent plant must not leave the box, or the strip vanishes at the edge of the screen
        mesh.bounds = bounds;
        mesh.UploadMeshData(markNoLongerReadable: true);
        return mesh;
    }
}
