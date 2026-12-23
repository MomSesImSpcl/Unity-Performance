using UnityEngine;

/// <summary>Animates a bounded set of cached effect layers.<br/>Update is O(N), N ≤ 64 cached children; no managed allocations per frame.</summary>
public sealed class ValidationActor : MonoBehaviour
{
    /// <summary>Cached transform/material arrays built once during setup.</summary>
    private Transform[] parts;
    /// <summary>Cached renderer materials; fixtures own these instances.</summary>
    private Material[] materials;
    /// <summary>Cached original material colors and local scales.</summary>
    private Color[] colors;
    /// <summary>Cached transform scales.</summary>
    private Vector3[] scales;
    /// <summary>Classification per child; no component lookups in the frame loop.</summary>
    private string[] names;
    /// <summary>Root origin and elapsed clock.</summary>
    private Vector3 origin;
    /// <summary>Clock and ready guard.</summary>
    private float began;
    /// <summary>Initialization marker.</summary>
    private bool ready;
    /// <summary>Root identity cached because Unity object name access can allocate.</summary>
    private string effectName;
    /// <summary>Cached shader property identifiers.</summary>
    private static readonly int ColorId = Shader.PropertyToID("_Color"), ErosionId = Shader.PropertyToID("_Erosion");

    /// <summary>Caches the finite hierarchy once.</summary>
    public void Initialize()
    {
        effectName = name; parts = GetComponentsInChildren<Transform>(true); materials = new Material[parts.Length]; colors = new Color[parts.Length]; scales = new Vector3[parts.Length]; names = new string[parts.Length]; origin = transform.position;
        for (int i = 0; i < parts.Length; i++) { names[i] = parts[i].name; scales[i] = parts[i].localScale; Renderer renderer = parts[i].GetComponent<Renderer>(); if (renderer != null && !(renderer is ParticleSystemRenderer)) { materials[i] = renderer.sharedMaterial; colors[i] = materials[i].GetColor(ColorId); } }
        ready = true; Restart();
    }

    /// <summary>Resets mesh presentation independently from emitter playback.</summary>
    public void Restart()
    {
        began = Time.time; if (!ready) return; transform.position = origin;
        for (int i = 0; i < parts.Length; i++) { parts[i].localScale = scales[i]; if (materials[i] != null) { materials[i].SetColor(ColorId, colors[i]); materials[i].SetFloat(ErosionId, 0f); } }
    }

    /// <summary>Restarts when a pooled fixture becomes active.</summary>
    private void OnEnable() { if (ready) Restart(); }
    /// <summary>Applies frame-driven presentation from cached data.</summary>
    private void Update() { if (ready) Sample(Time.time - began); }

    /// <summary>Samples the same authored mesh motion used by Editor captures.</summary>
    public void Sample(float time)
    {
        if (effectName == "magic-projectile") transform.position = origin + new Vector3(Mathf.Sin(time * 2f) * 0.8f, 0.4f, 0f);
        if (effectName == "healing") transform.position = origin + new Vector3(Mathf.Sin(time) * 0.4f, 0f, 0f);
        for (int i = 1; i < parts.Length; i++)
        {
            string item = names[i];
            if (item == "shockwave" || item == "ripple" || item == "reward-ring") parts[i].localScale = Vector3.one * Mathf.Lerp(0.1f, 2f, Mathf.Clamp01(time / 0.7f));
            if (item == "slash") parts[i].localScale = Vector3.one * Mathf.Lerp(0.5f, 1.4f, Mathf.Clamp01(time / 0.4f));
            if (item == "aura-ring" || item == "portal-rim") parts[i].localScale = Vector3.one * (1f + Mathf.Sin(time * 3f) * 0.08f);
            if (materials[i] != null)
            {
                if (item == "dissolving-body") materials[i].SetFloat(ErosionId, Mathf.Clamp01(time / 2f));
                if (item == "card") materials[i].SetFloat(ErosionId, Mathf.Clamp01(1f - time * 2f));
                if (item == "shockwave" || item == "ripple" || item == "slash") { Color tint = colors[i]; tint.a *= Mathf.Clamp01(1f - time / 0.8f); materials[i].SetColor(ColorId, tint); }
            }
        }
    }
}
