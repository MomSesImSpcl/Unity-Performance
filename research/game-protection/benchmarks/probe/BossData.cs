using UnityEngine;

public sealed class BossData : ScriptableObject
{
    [SerializeField] private string _unreleasedText = "UNRELEASED_TEXT_7735";
    [SerializeField] private Texture2D _unreleasedSkin;
    public Texture2D Skin { get => _unreleasedSkin; set => _unreleasedSkin = value; }
    public string Text { get => _unreleasedText; set => _unreleasedText = value; }
}
