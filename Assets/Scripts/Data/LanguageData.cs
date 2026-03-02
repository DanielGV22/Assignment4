using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LocData
{
    public string key;
    [TextArea(1, 4)] public string en;
    [TextArea(1, 4)] public string fr;
    [TextArea(1, 4)] public string sp;
}

public enum SupportedLanguage
{
    English,
    French,
    Spanish
}

[CreateAssetMenu(fileName = "Language", menuName = "Localization/Language")]
public class LanguageData : ScriptableObject
{
    public SupportedLanguage currentLanguage = SupportedLanguage.English;
    public List<LocData> locEntries = new List<LocData>();

    private Dictionary<string, LocData> lookup;

    private void OnEnable()
    {
        BuildLookup();
    }

    public void BuildLookup()
    {
        lookup = new Dictionary<string, LocData>(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in locEntries)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.key))
                continue;

            if (!lookup.ContainsKey(entry.key))
                lookup.Add(entry.key, entry);
            else
                Debug.LogWarning($"[LanguageData] Duplicate loc key ignored: {entry.key}", this);
        }
    }

    public string GetText(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return "";

        if (lookup == null || lookup.Count != locEntries.Count)
            BuildLookup();

        if (!lookup.TryGetValue(key, out var entry) || entry == null)
        {
            Debug.LogWarning($"[LanguageData] Missing localization key: {key}", this);
            return key; // show key as fallback
        }

        // Assignment rule: FR/SP can just be English prefixed.
        // We store fr/sp anyway, but we can enforce the rule here to be safe.
        switch (currentLanguage)
        {
            case SupportedLanguage.French:
                return "[FR] " + entry.en;

            case SupportedLanguage.Spanish:
                return "[SP] " + entry.en;

            default:
                return entry.en;
        }
    }
}