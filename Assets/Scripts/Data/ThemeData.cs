using UnityEngine;

[CreateAssetMenu(fileName = "Theme", menuName = "UI/Theme")]
public class ThemeData : ScriptableObject
{
    [Header("Regular Text")]
    public Font regularFontType;
    public Color regularFontColor = Color.white;

    [Header("Regular Button Style")]
    public Sprite regularButtonSprite;

    [Header("Special Text")]
    public Font specialFontType;
    public Color specialFontColor = Color.white;

    [Header("Special Style (optional)")]
    public Sprite specialButtonSprite;
}