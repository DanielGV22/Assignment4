using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "Cards/Card Data")]
public class CardData : ScriptableObject
{
    [Header("Localization Keys")]
    public string locNameKey;
    public string locDescriptionKey;

    [Header("Card Info")]
    public string type;
    public int cost;
    public int attack;
    public int defense;

    [Header("Visual")]
    public Sprite image;
}