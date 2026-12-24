// Gives the shader of one uGUI Graphic the size of its rect, the area of its sprite, and values that change at runtime.
// Nothing to replace. Needs: a material with _RectSize and _SpriteRect on the Graphic (see UguiEffect.shader), and this
// component below the Graphic and below a Mask on the same object, because uGUI asks the components in that order.
// Each object gets its own material and is therefore not batched with others.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Sprites;
using UnityEngine.UI;

/// <summary>
/// Writes size, sprite area and own values into a private copy of the material of a <see cref="Graphic"/>. <br/>
/// <i>The copy is made from the material that masking has already changed, so <see cref="Mask"/> keeps working.</i>
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(Graphic))]
public sealed class UiEffectSize : UIBehaviour, IMaterialModifier
{
    /// <summary>Id of <c>_RectSize</c>: width and height of the rect in UI units.</summary>
    private static readonly int RectSizeId = Shader.PropertyToID("_RectSize");

    /// <summary>Id of <c>_SpriteRect</c>: corner and size of the shown area in the texture, 0 to 1.</summary>
    private static readonly int SpriteRectId = Shader.PropertyToID("_SpriteRect");

    /// <summary>Values of <see cref="SetFloat"/>, kept because uGUI can ask for a fresh material at any time.</summary>
    private readonly Dictionary<int, float> _floats = new Dictionary<int, float>();

    /// <summary>Values of <see cref="SetVector"/>, kept for the same reason as <see cref="_floats"/>.</summary>
    private readonly Dictionary<int, Vector4> _vectors = new Dictionary<int, Vector4>();

    /// <summary>The graphic on the same object.</summary>
    private Graphic _graphic;

    /// <summary>The private copy, or <see langword="null"/> before the first rebuild.</summary>
    private Material _material;

    /// <summary>
    /// Changes a number of the shader, for example a fill amount. <br/>
    /// <i>Cheap enough for every frame: no Canvas rebuild, no allocation after the first call per property.</i>
    /// </summary>
    /// <param name="propertyId">Id from <see cref="Shader.PropertyToID"/>.</param>
    /// <param name="value">The new value.</param>
    public void SetFloat(int propertyId, float value)
    {
        _floats[propertyId] = value;
        if (_material != null)
        {
            _material.SetFloat(propertyId, value);
        }
    }

    /// <summary>
    /// Changes a vector or color of the shader. <br/>
    /// <i>A color has to be passed in linear space: <c>color.linear</c> if the project uses linear color space.</i>
    /// </summary>
    /// <param name="propertyId">Id from <see cref="Shader.PropertyToID"/>.</param>
    /// <param name="value">The new value.</param>
    public void SetVector(int propertyId, Vector4 value)
    {
        _vectors[propertyId] = value;
        if (_material != null)
        {
            _material.SetVector(propertyId, value);
        }
    }

    public Material GetModifiedMaterial(Material baseMaterial)
    {
        if (!IsActive())
        {
            return baseMaterial;
        }

        if (_material == null)
        {
            _material = new Material(baseMaterial) { hideFlags = HideFlags.HideAndDontSave };
        }
        else
        {
            _material.shader = baseMaterial.shader;
            _material.CopyPropertiesFromMaterial(baseMaterial);
        }

        foreach (KeyValuePair<int, float> entry in _floats)
        {
            _material.SetFloat(entry.Key, entry.Value);
        }

        foreach (KeyValuePair<int, Vector4> entry in _vectors)
        {
            _material.SetVector(entry.Key, entry.Value);
        }

        WriteRects();
        return _material;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        _graphic = GetComponent<Graphic>();
        // Fires for a new size and for a new sprite. A sprite from the same atlas does not refresh the material.
        _graphic.RegisterDirtyVerticesCallback(WriteRects);
        _graphic.SetMaterialDirty();
    }

    protected override void OnDisable()
    {
        _graphic.UnregisterDirtyVerticesCallback(WriteRects);
        // Makes the graphic drop the copy before the next frame is drawn.
        _graphic.SetMaterialDirty();
        if (Application.isPlaying)
        {
            Destroy(_material);
        }
        else
        {
            DestroyImmediate(_material);
        }

        _material = null;
        base.OnDisable();
    }

    /// <summary>Writes the current size and sprite area into <see cref="_material"/>.</summary>
    private void WriteRects()
    {
        if (_material == null)
        {
            return;
        }

        _material.SetVector(RectSizeId, _graphic.GetPixelAdjustedRect().size);
        _material.SetVector(SpriteRectId, FindSpriteRect());
    }

    /// <summary>Finds the part of the texture that the graphic shows.</summary>
    /// <returns>Corner in xy and size in zw, 0 to 1; the whole texture for a graphic without a sprite.</returns>
    private Vector4 FindSpriteRect()
    {
        if (_graphic is RawImage rawImage)
        {
            Rect uvRect = rawImage.uvRect;
            return new Vector4(uvRect.x, uvRect.y, uvRect.width, uvRect.height);
        }

        if (_graphic is Image image && image.overrideSprite != null)
        {
            Vector4 corners = DataUtility.GetOuterUV(image.overrideSprite);
            return new Vector4(corners.x, corners.y, corners.z - corners.x, corners.w - corners.y);
        }

        return new Vector4(0f, 0f, 1f, 1f);
    }
}
