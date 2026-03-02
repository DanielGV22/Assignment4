using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CardList", menuName = "Cards/Card List")]
public class CardList : ScriptableObject
{
    [Tooltip("Each entry is a Resources path to a CardData asset, e.g. \"Cards/Card_Fireball\"")]
    public List<string> cardResourcePaths = new List<string>();

    private Dictionary<string, CardData> cache;

    private void OnEnable()
    {
        cache = new Dictionary<string, CardData>();
    }

    /// <summary>
    /// Loads a CardData from Resources if not already cached.
    /// Returns null if the path is invalid or missing.
    /// </summary>
    public CardData GetCard(string resourcePath)
    {
        if (string.IsNullOrWhiteSpace(resourcePath))
        {
            Debug.LogError("[CardList] Resource path is empty.");
            return null;
        }

        if (cache != null && cache.TryGetValue(resourcePath, out var cached) && cached != null)
            return cached;

        var loaded = Resources.Load<CardData>(resourcePath);
        if (loaded == null)
        {
            Debug.LogError($"[CardList] Could not load CardData at Resources path: \"{resourcePath}\"");
            return null;
        }

        cache ??= new Dictionary<string, CardData>();
        cache[resourcePath] = loaded;
        return loaded;
    }
}