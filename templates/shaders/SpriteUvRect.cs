// Tells the shader of a SpriteRenderer where its sprite lies in the texture, so that an effect can use coordinates from
// 0 to 1 over the sprite: local = (uv - _SpriteRect.xy) / _SpriteRect.zw (see UrpSprite.shader).
// Nothing to replace. Add it to every SpriteRenderer whose sprite comes from an atlas or a sprite sheet.
using UnityEngine;

/// <summary>
/// Writes the texture area of the current sprite as <c>_SpriteRect</c> to the <see cref="SpriteRenderer"/>. <br/>
/// <i>Works for tightly packed sprites too, where <see cref="Sprite.textureRect"/> throws an exception.</i> <br/>
/// <i>Not supported: atlases with Allow Rotation; a rotated sprite would need more than an offset and a size.</i>
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public sealed class SpriteUvRect : MonoBehaviour
{
    /// <summary>Id of <c>_SpriteRect</c>: corner in xy and size in zw, 0 to 1.</summary>
    private static readonly int SpriteRectId = Shader.PropertyToID("_SpriteRect");

    /// <summary>The renderer on the same object.</summary>
    private SpriteRenderer _renderer;

    /// <summary>Carries the value to <see cref="_renderer"/> without a material copy.</summary>
    private MaterialPropertyBlock _block;

    private void OnEnable()
    {
        _block ??= new MaterialPropertyBlock();
        _renderer = GetComponent<SpriteRenderer>();
        _renderer.RegisterSpriteChangeCallback(WriteRect);
        WriteRect(_renderer);
    }

    private void OnDisable()
    {
        _renderer.UnregisterSpriteChangeCallback(WriteRect);
    }

    /// <summary>Writes the area of the current sprite; keeps the old one while there is no sprite.</summary>
    /// <param name="spriteRenderer">The renderer whose sprite has changed.</param>
    private void WriteRect(SpriteRenderer spriteRenderer)
    {
        Sprite sprite = spriteRenderer.sprite;
        if (sprite == null)
        {
            return;
        }

        // shortcut: Sprite.uv allocates an array per sprite change, cache the rect per sprite if animations change it often.
        Vector2[] uvs = sprite.uv;
        Vector2 min = uvs[0];
        Vector2 max = uvs[0];
        foreach (Vector2 uv in uvs)
        {
            min = Vector2.Min(min, uv);
            max = Vector2.Max(max, uv);
        }

        // Read first, because the block replaces everything that other scripts have set on this renderer.
        spriteRenderer.GetPropertyBlock(_block);
        _block.SetVector(SpriteRectId, new Vector4(min.x, min.y, max.x - min.x, max.y - min.y));
        spriteRenderer.SetPropertyBlock(_block);
    }
}
